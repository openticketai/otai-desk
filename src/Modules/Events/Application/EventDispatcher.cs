using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Domain;

namespace OtaiDesk.Modules.Events.Application;

public sealed class EventDispatcher(IEventOutboxStore outbox, IEventSubscriptionStore subscriptions, IWebhookLookup lookup, IWebhookPoster poster, TimeProvider clock)
{
    private const int GiveUpAfter = 8;

    public async Task DeliverPending(CancellationToken cancellationToken)
    {
        foreach (var notice in await outbox.Pending())
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (await Deliver(notice, cancellationToken))
            {
                await outbox.MarkDispatched(notice.Id, clock.GetUtcNow());
            }
            else
            {
                await outbox.NoteFailure(notice.Id, clock.GetUtcNow());
            }
        }
    }

    private async Task<bool> Deliver(PendingEvent notice, CancellationToken cancellationToken)
    {
        if (notice.Attempts >= GiveUpAfter)
        {
            return true;
        }
        var targets = (await subscriptions.Active(notice.OrganizationId)).Where(target => target.Events.Contains(notice.Type)).ToArray();
        if (targets.Length == 0)
        {
            return true;
        }
        var body = JsonSerializer.Serialize(Body(notice));
        var delivered = true;
        foreach (var target in targets)
        {
            if (!await Post(target, notice, body, cancellationToken))
            {
                delivered = false;
            }
        }
        return delivered;
    }

    private async Task<bool> Post(WebhookTarget target, PendingEvent notice, string body, CancellationToken cancellationToken)
    {
        try
        {
            var endpoint = WebhookEndpoint.Parse(target.Url);
            var addresses = endpoint.Literal is null ? await lookup.Resolve(endpoint.Host) : [endpoint.Literal];
            WebhookEndpoint.RequireReachable(endpoint, addresses);
            var timestamp = clock.GetUtcNow().ToUnixTimeSeconds();
            var headers = new Dictionary<string, string>
            {
                ["X-Desk-Timestamp"] = timestamp.ToString(CultureInfo.InvariantCulture),
                ["X-Desk-Signature"] = EventSignature.Sign(target.Secret, timestamp, body),
                ["X-Desk-Event-Id"] = notice.Id.ToString("D"),
            };
            return await poster.Post(new Uri(endpoint.Url), body, headers, cancellationToken);
        }
        catch (Exception ex) when (ex is OtaiDeskRejectedException or HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    private static EventBody Body(PendingEvent notice) => new(
        notice.Id,
        notice.Type,
        notice.OccurredAt,
        notice.OrganizationId,
        notice.SubjectKind,
        notice.SubjectId,
        notice.Data);

    private sealed record EventBody(
        [property: JsonPropertyName("id")] Guid Id,
        [property: JsonPropertyName("type")] string Type,
        [property: JsonPropertyName("occurred_at")] DateTimeOffset OccurredAt,
        [property: JsonPropertyName("organization_id")] Guid OrganizationId,
        [property: JsonPropertyName("subject_kind")] string SubjectKind,
        [property: JsonPropertyName("subject_id")] Guid SubjectId,
        [property: JsonPropertyName("data")] IReadOnlyDictionary<string, string> Data);
}
