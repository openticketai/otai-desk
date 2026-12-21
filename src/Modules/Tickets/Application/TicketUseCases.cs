using OtaiDesk.Cache;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Contracts;
using OtaiDesk.Modules.Sla.Contracts;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Tickets.Application;

public sealed record NewTicket(string Title, string Status, TicketFields Fields, IReadOnlyDictionary<string, string> Attributes);

public sealed class TicketUseCases(
    ITicketStore store,
    ITicketAttributeDefinitions definitions,
    TicketProvider provider,
    TimeProvider clock,
    ISlaClocks clocks,
    IDeskEvents events,
    DeskDbGate gate,
    IWorkSignal signals)
{
    public async Task<IReadOnlyList<TicketRead>> Search(Actor actor, TicketFilter filter)
    {
        await using var hold = await gate.EnterAsync();
        provider.RequireDesk();
        var known = await definitions.For(actor);
        var tickets = await store.Search(actor.OrganizationId, ToQuery(filter), actor.Id);
        return tickets.Select(ticket => Read(actor, ticket, known)).ToList();
    }

    private static TicketQuery ToQuery(TicketFilter filter)
    {
        var clauses = new List<TicketClause>();
        Add(clauses, "status", filter.Status);
        Add(clauses, "queue", filter.Queue);
        Add(clauses, "priority", filter.Priority);
        return new TicketQuery(clauses);
    }

    private static void Add(List<TicketClause> clauses, string field, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            clauses.Add(new TicketClause(field, "equals", value));
        }
    }

    public async Task<TicketRead> Get(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        provider.RequireDesk();
        return Read(actor, await Load(actor, id), await definitions.For(actor));
    }

    public async Task<IReadOnlyList<TicketAttributeDefinition>> Definitions(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await definitions.For(actor);
    }

    public async Task<TicketRead> Create(Actor actor, NewTicket draft)
    {
        await using var hold = await gate.EnterAsync();
        provider.RequireDesk();
        var known = await definitions.For(actor);
        RequireFields(actor, draft.Fields);
        RequireAttributeWrites(actor, draft.Attributes.Keys);
        var values = ValuesByDefinition(known, draft.Attributes, requireAll: true);
        var sequence = await store.Count(actor.OrganizationId) + 1;
        var ticket = Ticket.Open(actor.OrganizationId, sequence, draft.Title, draft.Status, draft.Fields, actor.Id, clock.GetUtcNow());
        ticket.SetAttributes(values);
        store.Add(ticket);
        await clocks.Attach(actor, ticket.Id, ticket.CreatedAt);
        await clocks.NoteSolved(actor, ticket.Id, ticket.CreatedAt, ticket.Status);
        Raise(ticket, "ticket.created", ticket.CreatedAt);
        await Saved();
        return Read(actor, ticket, known);
    }

    public async Task<TicketRead> Update(Actor actor, Guid id, TicketChange change, IReadOnlyDictionary<string, string>? attributes)
    {
        await using var hold = await gate.EnterAsync();
        provider.RequireDesk();
        var ticket = await Load(actor, id);
        var known = await definitions.For(actor);
        RequireChange(actor, change);
        if (attributes is not null)
        {
            RequireAttributeWrites(actor, attributes.Keys);
            ticket.SetAttributes(ValuesByDefinition(known, attributes, requireAll: false));
        }
        var now = clock.GetUtcNow();
        var queueBefore = ticket.Queue;
        ticket.Change(change, now);
        await clocks.NoteSolved(actor, ticket.Id, now, ticket.Status);
        Raise(ticket, "ticket.updated", now);
        if (queueBefore != ticket.Queue)
        {
            Raise(ticket, "ticket.moved", now);
        }
        await Saved();
        return Read(actor, ticket, known);
    }

    public async Task Archive(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        provider.RequireDesk();
        var ticket = await Load(actor, id);
        var now = clock.GetUtcNow();
        ticket.Archive(now);
        Raise(ticket, "ticket.updated", now);
        await Saved();
    }

    public async Task<Article> Reply(Actor actor, Guid ticketId, ArticleDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        provider.RequireDesk();
        var ticket = await Load(actor, ticketId);
        var article = ticket.Reply(draft, actor.Id, actor.Email, clock.GetUtcNow());
        await clocks.NoteReply(actor, ticket.Id, article.CreatedAt, draft.SenderType);
        Raise(ticket, "ticket.replied", article.CreatedAt, new Dictionary<string, string>
        {
            ["article_id"] = article.Id.ToString("D"),
            ["body"] = article.Body,
            ["subject"] = article.Subject,
            ["sender_type"] = article.SenderType,
            ["is_internal"] = article.IsInternal ? "true" : "false",
        });
        await Saved();
        return article;
    }

    private async Task Saved()
    {
        await store.Save();
        await signals.Signal(WorkSignals.Outbox);
    }

    private void Raise(Ticket ticket, string type, DateTimeOffset when, IReadOnlyDictionary<string, string>? extra = null)
    {
        var data = new Dictionary<string, string>
        {
            ["ticket_number"] = ticket.TicketNumber,
            ["title"] = ticket.Title,
            ["status"] = ticket.Status,
        };
        Add(data, "queue", ticket.Queue);
        Add(data, "priority", ticket.Priority);
        Add(data, "type", ticket.TicketType);
        Add(data, "service", ticket.Service);
        if (extra is not null)
        {
            foreach (var (key, value) in extra)
            {
                data[key] = value;
            }
        }
        events.Raise(ticket.OrganizationId, new DeskEvent(type, "ticket", ticket.Id, data), when);
    }

    private static void Add(Dictionary<string, string> data, string key, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            data[key] = value;
        }
    }

    private async Task<Ticket> Load(Actor actor, Guid id)
    {
        return await store.Find(actor.OrganizationId, id) ?? throw new OtaiDeskRejectedException("Ticket not found");
    }

    private static Dictionary<Guid, string> ValuesByDefinition(IReadOnlyList<TicketAttributeDefinition> known, IReadOnlyDictionary<string, string> attributes, bool requireAll)
    {
        AttributeKinds.CheckWrite(known.Select(definition => definition.Snapshot()), attributes, requireAll);
        var byName = known.ToDictionary(definition => definition.Name);
        return attributes.ToDictionary(pair => byName[pair.Key].Id, pair => pair.Value);
    }

    private static TicketRead Read(Actor actor, Ticket ticket, IReadOnlyList<TicketAttributeDefinition> known)
    {
        var names = known.ToDictionary(definition => definition.Id, definition => definition.Name);
        var attributes = ticket.Values
            .Where(value => names.ContainsKey(value.DefinitionId) && actor.Rights.Contains(PrivilegeCatalog.Name("ticket", names[value.DefinitionId], false)))
            .OrderBy(value => names[value.DefinitionId], StringComparer.Ordinal)
            .ToDictionary(value => names[value.DefinitionId], value => value.Value);
        return new TicketRead(ticket, attributes);
    }

    private static void RequireFields(Actor actor, TicketFields fields)
    {
        RequireAttributeWrite(actor, "status");
        RequireIfPresent(actor, "queue", fields.Queue);
        RequireIfPresent(actor, "priority", fields.Priority);
        RequireIfPresent(actor, "type", fields.Type);
        RequireIfPresent(actor, "service", fields.Service);
    }

    private static void RequireChange(Actor actor, TicketChange change)
    {
        if (!string.IsNullOrWhiteSpace(change.Status))
        {
            RequireAttributeWrite(actor, "status");
        }
        RequireIfPresent(actor, "queue", change.Fields.Queue);
        RequireIfPresent(actor, "priority", change.Fields.Priority);
        RequireIfPresent(actor, "type", change.Fields.Type);
        RequireIfPresent(actor, "service", change.Fields.Service);
    }

    private static void RequireAttributeWrites(Actor actor, IEnumerable<string> names)
    {
        foreach (var name in names)
        {
            RequireAttributeWrite(actor, name);
        }
    }

    private static void RequireIfPresent(Actor actor, string name, string? value)
    {
        if (value is not null)
        {
            RequireAttributeWrite(actor, name);
        }
    }

    private static void RequireAttributeWrite(Actor actor, string name)
    {
        if (!actor.Rights.Contains(PrivilegeCatalog.Name("ticket", name, true)))
        {
            throw new OtaiDeskRejectedException($"You cannot change {name}");
        }
    }
}
