using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Events.Application;
using OtaiDesk.Modules.Events.Contracts;

namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class EventOutboxStore(OtaiDeskDb db) : IEventOutboxStore, IDeskEvents
{
    private const int GiveUpAfter = 8;

    public void Raise(Guid organizationId, DeskEvent notice, DateTimeOffset occurredAt)
    {
        db.Set<OutboxMessageRow>().Add(new OutboxMessageRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            Type = notice.Type,
            SubjectKind = notice.SubjectKind,
            SubjectId = notice.SubjectId,
            Payload = JsonSerializer.Serialize(notice.Data),
            OccurredAt = occurredAt,
        });
    }

    public async Task<IReadOnlyList<PendingEvent>> Pending()
    {
        var pending = (db.Database.ProviderName ?? "").Contains("Sqlite", StringComparison.Ordinal)
            ? db.Set<OutboxMessageRow>().FromSqlRaw("""SELECT * FROM "OutboxMessages" WHERE "DispatchedAt" IS NULL ORDER BY rowid""")
            : db.Set<OutboxMessageRow>().FromSqlRaw("""SELECT * FROM "OutboxMessages" WHERE "DispatchedAt" IS NULL ORDER BY "OccurredAt", ctid""");
        var rows = await pending.ToListAsync();
        return rows.OrderBy(row => row.OccurredAt).Select(row => new PendingEvent(
            row.Id,
            row.OrganizationId,
            row.Type,
            row.SubjectKind,
            row.SubjectId,
            JsonSerializer.Deserialize<Dictionary<string, string>>(row.Payload) ?? [],
            row.OccurredAt,
            row.Attempts)).ToList();
    }

    public async Task MarkDispatched(Guid id, DateTimeOffset when)
    {
        var row = await db.Set<OutboxMessageRow>().FirstAsync(item => item.Id == id);
        row.DispatchedAt = when;
        await db.SaveChangesAsync();
    }

    public async Task NoteFailure(Guid id, DateTimeOffset when)
    {
        var row = await db.Set<OutboxMessageRow>().FirstAsync(item => item.Id == id);
        row.Attempts += 1;
        if (row.Attempts >= GiveUpAfter)
        {
            row.DispatchedAt = when;
        }
        await db.SaveChangesAsync();
    }
}
