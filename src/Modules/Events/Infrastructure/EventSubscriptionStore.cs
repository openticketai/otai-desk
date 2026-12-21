using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Application;

namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class EventSubscriptionStore(OtaiDeskDb db, string secretKey) : IEventSubscriptionStore
{
    public async Task Add(NewSubscription subscription)
    {
        var (nonce, cipher) = SigningSecretBox.Seal(secretKey, subscription.Secret);
        db.Set<EventSubscriptionRow>().Add(new EventSubscriptionRow
        {
            Id = subscription.Id,
            OrganizationId = subscription.OrganizationId,
            Url = subscription.Url,
            EventsJson = JsonSerializer.Serialize(subscription.Events),
            SecretNonce = nonce,
            SecretCipher = cipher,
            CreatedAt = subscription.CreatedAt,
        });
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<EventSubscription>> List(Guid organizationId)
    {
        var rows = await db.Set<EventSubscriptionRow>().Where(row => row.OrganizationId == organizationId && row.RevokedAt == null).ToListAsync();
        return rows.OrderBy(row => row.CreatedAt).Select(Read).ToList();
    }

    public async Task Revoke(Guid organizationId, Guid id, DateTimeOffset when)
    {
        var row = await db.Set<EventSubscriptionRow>().FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == organizationId && item.RevokedAt == null);
        if (row is null)
        {
            throw new OtaiDeskRejectedException("Event subscription not found");
        }
        row.RevokedAt = when;
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<WebhookTarget>> Active(Guid organizationId)
    {
        var rows = await db.Set<EventSubscriptionRow>().Where(row => row.OrganizationId == organizationId && row.RevokedAt == null).ToListAsync();
        return rows.Select(row => new WebhookTarget(row.Id, row.Url, JsonSerializer.Deserialize<string[]>(row.EventsJson) ?? [], SigningSecretBox.Open(secretKey, row.SecretNonce, row.SecretCipher))).ToList();
    }

    private static EventSubscription Read(EventSubscriptionRow row) =>
        new(row.Id, row.Url, JsonSerializer.Deserialize<string[]>(row.EventsJson) ?? [], row.CreatedAt);
}
