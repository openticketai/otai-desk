using System.Globalization;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Tickets.Contracts;

public sealed record TicketClause(string Field, string Operator, string Value);

public sealed record TicketQuery(IReadOnlyList<TicketClause> Filters);

public sealed record TicketHit(
    Guid Id,
    string Number,
    string Title,
    string Status,
    string? Queue,
    string? Priority,
    string? Type,
    string? Service,
    Guid? RequesterId,
    string? RequesterName,
    Guid? AssigneeId,
    string? AssigneeName,
    DateTimeOffset UpdatedAt,
    IReadOnlyDictionary<string, string> Attributes);

public sealed record TicketColumn(string Key, string Label);

public static class TicketColumns
{
    public static readonly TicketColumn[] BuiltIn =
    [
        new("number", "Number"),
        new("title", "Title"),
        new("status", "Status"),
        new("queue", "Queue"),
        new("priority", "Priority"),
        new("type", "Type"),
        new("service", "Service"),
        new("updated", "Updated"),
        new("requester", "Requester"),
        new("assignee", "Assignee"),
    ];

    public static readonly string[] SqlFields = ["number", "title", "status", "queue", "priority", "type", "service"];

    public static bool IsBuiltIn(string key) => BuiltIn.Any(column => column.Key == key);
}

public static class TicketText
{
    public static string Instant(DateTimeOffset instant) => instant.ToUniversalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static string InstantSort(DateTimeOffset instant) => instant.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
}

public interface ITicketCatalog
{
    Task<IReadOnlyList<TicketHit>> Search(Actor actor, TicketQuery query);

    Task<int> Count(Actor actor, TicketQuery query);

    Task<IReadOnlyList<TicketColumn>> Columns(Actor actor);
}
