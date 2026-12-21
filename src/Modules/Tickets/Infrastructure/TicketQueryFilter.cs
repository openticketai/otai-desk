using OtaiDesk.Domain;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;

namespace OtaiDesk.Modules.Tickets.Infrastructure;

internal static class TicketQueryFilter
{
    public static IQueryable<Ticket> ApplySql(IQueryable<Ticket> query, TicketClause clause)
    {
        var value = Required(clause);
        var contains = clause.Operator == "contains";
        return clause.Field switch
        {
            "number" => contains
                ? query.Where(row => row.TicketNumber.ToLower().Contains(value))
                : query.Where(row => row.TicketNumber.ToLower() == value),
            "title" => contains
                ? query.Where(row => row.Title.ToLower().Contains(value))
                : query.Where(row => row.Title.ToLower() == value),
            "status" => contains
                ? query.Where(row => row.Status.ToLower().Contains(value))
                : query.Where(row => row.Status.ToLower() == value),
            "queue" => contains
                ? query.Where(row => row.Queue != null && row.Queue.ToLower().Contains(value))
                : query.Where(row => row.Queue != null && row.Queue.ToLower() == value),
            "priority" => contains
                ? query.Where(row => row.Priority != null && row.Priority.ToLower().Contains(value))
                : query.Where(row => row.Priority != null && row.Priority.ToLower() == value),
            "type" => contains
                ? query.Where(row => row.TicketType != null && row.TicketType.ToLower().Contains(value))
                : query.Where(row => row.TicketType != null && row.TicketType.ToLower() == value),
            "service" => contains
                ? query.Where(row => row.Service != null && row.Service.ToLower().Contains(value))
                : query.Where(row => row.Service != null && row.Service.ToLower() == value),
            _ => throw new OtaiDeskRejectedException($"Unknown ticket field: {clause.Field}"),
        };
    }

    public static bool MatchesRest(Ticket ticket, TicketClause clause, IReadOnlyDictionary<Guid, string> users, IReadOnlyDictionary<Guid, string> definitions, Guid actorId)
    {
        var value = Required(clause);
        return clause.Field switch
        {
            "updated" => Compare(TicketText.Instant(ticket.UpdatedAt), clause.Operator, value),
            "assignee" => Person(ticket.AssigneeId, users, clause.Operator, value, actorId),
            "requester" => Person(ticket.RequesterId, users, clause.Operator, value, actorId),
            _ => Attribute(ticket, clause, definitions, value),
        };
    }

    private static bool Person(Guid? id, IReadOnlyDictionary<Guid, string> users, string op, string value, Guid actorId)
    {
        if (value == "me")
        {
            return op == "equals" && id == actorId;
        }
        if (Guid.TryParse(value, out var parsed) && op == "equals")
        {
            return id == parsed;
        }
        var name = id is Guid userId && users.TryGetValue(userId, out var found) ? found : "";
        return Compare(name, op, value);
    }

    private static bool Attribute(Ticket ticket, TicketClause clause, IReadOnlyDictionary<Guid, string> definitions, string value)
    {
        var match = ticket.Values.FirstOrDefault(item => definitions.TryGetValue(item.DefinitionId, out var name) && name.Equals(clause.Field, StringComparison.OrdinalIgnoreCase));
        return Compare(match?.Value ?? "", clause.Operator, value);
    }

    private static bool Compare(string text, string op, string value)
    {
        return op switch
        {
            "equals" => text.Equals(value, StringComparison.OrdinalIgnoreCase),
            "contains" => text.Contains(value, StringComparison.OrdinalIgnoreCase),
            _ => throw new OtaiDeskRejectedException($"Filter {op} is not allowed"),
        };
    }

    private static string Required(TicketClause clause)
    {
        if (clause.Operator is not ("equals" or "contains"))
        {
            throw new OtaiDeskRejectedException($"Filter {clause.Operator} is not allowed");
        }
        var value = clause.Value.Trim().ToLowerInvariant();
        if (value.Length == 0)
        {
            throw new OtaiDeskRejectedException("Filter value is required");
        }
        return value;
    }
}
