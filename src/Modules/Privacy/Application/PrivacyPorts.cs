using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Privacy.Domain;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Privacy.Application;

public sealed record StoredPerson(Guid Id, Guid OrganizationId, string Email, string DisplayName, bool IsActive);

public interface IPrivacyStore
{
    Task<StoredPerson?> Find(Guid id);

    Task<IReadOnlyList<Guid>> Organizations();

    Task Archive(Guid id, string email);

    Task ReplaceEmail(Guid organizationId, string email, string replacement);

    Task DeleteChats(Guid userId);

    Task AddChat(Guid organizationId, Guid userId, string body, DateTimeOffset createdAt);

    Task EnsureRules(Guid organizationId, IReadOnlyList<RetentionSpan> spans);

    Task<IReadOnlyList<RetentionSpan>> Rules(Guid organizationId);

    Task SaveRules(Guid organizationId, IReadOnlyList<RetentionSpan> spans);

    Task DeleteExpired(Guid organizationId, DateTimeOffset faqsBefore, DateTimeOffset chatsBefore);
}

public interface IErasureLedger
{
    Task Record(Guid id);

    Task<IReadOnlyList<Guid>> Read();
}

public sealed class PrivacyUseCases(IPrivacyStore store, ITicketPrivacy tickets, IErasureLedger ledger, TimeProvider clock, DeskDbGate gate)
{
    public async Task EraseOwn(Actor actor, Guid protectedUserId)
    {
        await using var hold = await gate.EnterAsync();
        if (actor.Id == protectedUserId)
        {
            throw new OtaiDeskRejectedException("This user stays active");
        }
        var person = await store.Find(actor.Id) ?? throw new OtaiDeskRejectedException("User not found");
        if (ErasureMarks.IsArchivedEmail(person.Email))
        {
            throw new OtaiDeskRejectedException("This person is already archived");
        }
        await Erase(person);
        await ledger.Record(person.Id);
    }

    public async Task ApplyLedger()
    {
        await using var hold = await gate.EnterAsync();
        foreach (var id in await ledger.Read())
        {
            var person = await store.Find(id);
            if (person is null)
            {
                continue;
            }
            await Erase(person);
        }
    }

    public async Task RecordChat(Actor actor, string body)
    {
        await using var hold = await gate.EnterAsync();
        var text = body.Trim();
        if (text.Length == 0)
        {
            throw new OtaiDeskRejectedException("body is required");
        }
        await store.AddChat(actor.OrganizationId, actor.Id, text, clock.GetUtcNow());
    }

    public async Task<IReadOnlyList<RetentionSpan>> Rules(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        RequireAdmin(actor);
        return await store.Rules(actor.OrganizationId);
    }

    public async Task<IReadOnlyList<RetentionSpan>> SaveRules(Actor actor, IReadOnlyList<RetentionSpan> spans)
    {
        await using var hold = await gate.EnterAsync();
        RequireAdmin(actor);
        if (spans.Count == 0)
        {
            throw new OtaiDeskRejectedException("Retention is required");
        }
        foreach (var span in spans)
        {
            RetentionKinds.Require(span.Kind, span.Hours);
        }
        await store.SaveRules(actor.OrganizationId, spans);
        return await store.Rules(actor.OrganizationId);
    }

    public async Task ApplyAll(DateTimeOffset now)
    {
        await using var hold = await gate.EnterAsync();
        foreach (var organizationId in await store.Organizations())
        {
            await store.EnsureRules(organizationId, RetentionKinds.Initial);
            await Apply(organizationId, now);
        }
    }

    private async Task Erase(StoredPerson person)
    {
        var email = ErasureMarks.Email(person.Id);
        var previous = person.Email;
        await store.Archive(person.Id, email);
        await tickets.Blank(person.OrganizationId, person.Id, email);
        if (!ErasureMarks.IsArchivedEmail(previous))
        {
            await store.ReplaceEmail(person.OrganizationId, previous, email);
        }
        await store.DeleteChats(person.Id);
    }

    private async Task Apply(Guid organizationId, DateTimeOffset now)
    {
        var rules = await store.Rules(organizationId);
        await tickets.DeleteExpired(organizationId, Cutoff(rules, RetentionKinds.Ticket, now), Cutoff(rules, RetentionKinds.Article, now));
        await store.DeleteExpired(organizationId, Cutoff(rules, RetentionKinds.Faq, now), Cutoff(rules, RetentionKinds.AiChat, now));
    }

    private static DateTimeOffset Cutoff(IReadOnlyList<RetentionSpan> rules, string kind, DateTimeOffset now)
    {
        var span = rules.FirstOrDefault(rule => rule.Kind == kind) ?? throw new OtaiDeskRejectedException($"Retention for {kind} is not set");
        return now - TimeSpan.FromHours(span.Hours);
    }

    private static void RequireAdmin(Actor actor)
    {
        if (!actor.Rights.Contains(Rights.UsersManage))
        {
            throw new OtaiDeskRejectedException("Missing right users:manage");
        }
    }
}
