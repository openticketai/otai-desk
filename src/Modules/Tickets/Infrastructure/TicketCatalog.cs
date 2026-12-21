using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Tickets.Infrastructure;

public sealed class TicketCatalog(ITicketStore store, ITicketAttributeDefinitions definitions, OtaiDeskDb db, TicketProvider provider) : ITicketCatalog
{
    public async Task<IReadOnlyList<TicketHit>> Search(Actor actor, TicketQuery query)
    {
        provider.RequireDesk();
        var tickets = await store.Search(actor.OrganizationId, query, actor.Id);
        return await Hits(actor, tickets);
    }

    public async Task<int> Count(Actor actor, TicketQuery query)
    {
        provider.RequireDesk();
        return await store.Count(actor.OrganizationId, query, actor.Id);
    }

    public async Task<IReadOnlyList<TicketColumn>> Columns(Actor actor)
    {
        var custom = await definitions.For(actor);
        var extra = custom
            .Where(definition => !TicketColumns.IsBuiltIn(definition.Name))
            .OrderBy(definition => definition.Label, StringComparer.Ordinal)
            .Select(definition => new TicketColumn(definition.Name, definition.Label));
        return TicketColumns.BuiltIn.Concat(extra).ToList();
    }

    private async Task<IReadOnlyList<TicketHit>> Hits(Actor actor, IReadOnlyList<Ticket> tickets)
    {
        var known = await definitions.For(actor);
        var users = await db.Users.Where(row => row.OrganizationId == actor.OrganizationId).ToDictionaryAsync(row => row.Id, row => row.DisplayName);
        return tickets.Select(ticket => Hit(ticket, known, users)).ToList();
    }

    private static TicketHit Hit(Ticket ticket, IReadOnlyList<TicketAttributeDefinition> known, IReadOnlyDictionary<Guid, string> users)
    {
        var names = known.ToDictionary(definition => definition.Id, definition => definition.Name);
        var attributes = ticket.Values
            .Where(value => names.ContainsKey(value.DefinitionId))
            .ToDictionary(value => names[value.DefinitionId], value => value.Value);
        return new TicketHit(
            ticket.Id,
            ticket.TicketNumber,
            ticket.Title,
            ticket.Status,
            ticket.Queue,
            ticket.Priority,
            ticket.TicketType,
            ticket.Service,
            ticket.RequesterId,
            Name(users, ticket.RequesterId),
            ticket.AssigneeId,
            Name(users, ticket.AssigneeId),
            ticket.UpdatedAt,
            attributes);
    }

    private static string? Name(IReadOnlyDictionary<Guid, string> users, Guid? id)
    {
        return id is Guid userId && users.TryGetValue(userId, out var name) ? name : null;
    }
}
