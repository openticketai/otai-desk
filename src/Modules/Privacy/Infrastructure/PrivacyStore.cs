using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Privacy.Application;
using OtaiDesk.Modules.Privacy.Domain;

namespace OtaiDesk.Modules.Privacy.Infrastructure;

public sealed class AiChatRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid UserId { get; set; }
    public required string Body { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class RetentionRuleRow
{
    public Guid OrganizationId { get; set; }
    public required string Kind { get; set; }
    public int DurationHours { get; set; }
}

public sealed class PrivacyStore(OtaiDeskDb db) : IPrivacyStore
{
    public async Task<StoredPerson?> Find(Guid id)
    {
        var row = await db.Users.FirstOrDefaultAsync(user => user.Id == id);
        return row is null ? null : new StoredPerson(row.Id, row.OrganizationId, row.Email, row.DisplayName, row.IsActive);
    }

    public async Task<IReadOnlyList<Guid>> Organizations() => await db.Organizations.Select(row => row.Id).ToListAsync();

    public async Task Archive(Guid id, string email)
    {
        var row = await db.Users.FirstAsync(user => user.Id == id);
        row.Email = email;
        row.DisplayName = ErasureMarks.DisplayName;
        row.FirstName = ErasureMarks.DisplayName;
        row.LastName = "";
        row.PasswordHash = ErasureMarks.PasswordHash;
        row.OidcSubject = null;
        row.IsActive = false;
        await db.SaveChangesAsync();
    }

    public async Task ReplaceEmail(Guid organizationId, string email, string replacement)
    {
        var rows = await db.Faqs.Where(row => row.OrganizationId == organizationId && (row.Question.Contains(email) || row.Answer.Contains(email))).ToListAsync();
        foreach (var row in rows)
        {
            row.Question = row.Question.Replace(email, replacement, StringComparison.Ordinal);
            row.Answer = row.Answer.Replace(email, replacement, StringComparison.Ordinal);
        }
        await db.SaveChangesAsync();
    }

    public async Task DeleteChats(Guid userId)
    {
        var rows = await db.Set<AiChatRow>().Where(row => row.UserId == userId).ToListAsync();
        db.RemoveRange(rows);
        await db.SaveChangesAsync();
    }

    public async Task AddChat(Guid organizationId, Guid userId, string body, DateTimeOffset createdAt)
    {
        db.Set<AiChatRow>().Add(new AiChatRow
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            UserId = userId,
            Body = body,
            CreatedAt = createdAt,
        });
        await db.SaveChangesAsync();
    }

    public async Task EnsureRules(Guid organizationId, IReadOnlyList<RetentionSpan> spans)
    {
        var existing = await db.Set<RetentionRuleRow>().Where(row => row.OrganizationId == organizationId).Select(row => row.Kind).ToListAsync();
        foreach (var span in spans)
        {
            if (existing.Contains(span.Kind))
            {
                continue;
            }
            db.Set<RetentionRuleRow>().Add(new RetentionRuleRow
            {
                OrganizationId = organizationId,
                Kind = span.Kind,
                DurationHours = span.Hours,
            });
        }
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<RetentionSpan>> Rules(Guid organizationId)
    {
        var rows = await db.Set<RetentionRuleRow>().Where(row => row.OrganizationId == organizationId).OrderBy(row => row.Kind).ToListAsync();
        return rows.Select(row => new RetentionSpan(row.Kind, row.DurationHours)).ToList();
    }

    public async Task SaveRules(Guid organizationId, IReadOnlyList<RetentionSpan> spans)
    {
        var rows = await db.Set<RetentionRuleRow>().Where(row => row.OrganizationId == organizationId).ToListAsync();
        foreach (var span in spans)
        {
            var row = rows.FirstOrDefault(item => item.Kind == span.Kind);
            if (row is null)
            {
                db.Set<RetentionRuleRow>().Add(new RetentionRuleRow
                {
                    OrganizationId = organizationId,
                    Kind = span.Kind,
                    DurationHours = span.Hours,
                });
            }
            else
            {
                row.DurationHours = span.Hours;
            }
        }
        await db.SaveChangesAsync();
    }

    public async Task DeleteExpired(Guid organizationId, DateTimeOffset faqsBefore, DateTimeOffset chatsBefore)
    {
        var faqs = await db.Faqs.Where(row => row.OrganizationId == organizationId).ToListAsync();
        db.RemoveRange(faqs.Where(row => row.CreatedAt < faqsBefore));
        var chats = await db.Set<AiChatRow>().Where(row => row.OrganizationId == organizationId).ToListAsync();
        db.RemoveRange(chats.Where(row => row.CreatedAt < chatsBefore));
        await db.SaveChangesAsync();
    }
}
