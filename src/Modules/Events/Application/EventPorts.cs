using System.Net;

namespace OtaiDesk.Modules.Events.Application;

public sealed record EventSubscription(Guid Id, string Url, IReadOnlyList<string> Events, DateTimeOffset CreatedAt);

public sealed record CreatedEventSubscription(EventSubscription Subscription, string SigningSecret);

public sealed record NewSubscription(Guid Id, Guid OrganizationId, string Url, IReadOnlyList<string> Events, byte[] Secret, DateTimeOffset CreatedAt);

public sealed record WebhookTarget(Guid Id, string Url, IReadOnlyList<string> Events, byte[] Secret);

public sealed record PendingEvent(
    Guid Id,
    Guid OrganizationId,
    string Type,
    string SubjectKind,
    Guid SubjectId,
    IReadOnlyDictionary<string, string> Data,
    DateTimeOffset OccurredAt,
    int Attempts);

public interface IEventSubscriptionStore
{
    Task Add(NewSubscription subscription);

    Task<IReadOnlyList<EventSubscription>> List(Guid organizationId);

    Task Revoke(Guid organizationId, Guid id, DateTimeOffset when);

    Task<IReadOnlyList<WebhookTarget>> Active(Guid organizationId);
}

public interface IEventOutboxStore
{
    Task<IReadOnlyList<PendingEvent>> Pending();

    Task MarkDispatched(Guid id, DateTimeOffset when);

    Task NoteFailure(Guid id, DateTimeOffset when);
}

public interface IWebhookLookup
{
    Task<IReadOnlyList<IPAddress>> Resolve(string host);
}

public interface IWebhookPoster
{
    Task<bool> Post(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken);
}
