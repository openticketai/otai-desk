using OtaiDesk.Domain;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Tickets.Application;

public sealed record TicketFilter(string? Status, string? Queue, string? Priority);

public sealed record TicketAttributeDefinition(Guid Id, string Name, string Label, string ValueKind, string InputKind, string ViewKind, string GroupName, bool Required, IReadOnlyList<string>? Options)
{
    public AttributeDefinitionSnapshot Snapshot() => new(Name, ValueKind, Required, Options);
}

public sealed record TicketRead(Ticket Ticket, IReadOnlyDictionary<string, string> Attributes);

public interface ITicketStore
{
    Task<IReadOnlyList<Ticket>> Search(Guid organizationId, TicketQuery query, Guid actorId);

    Task<Ticket?> Find(Guid organizationId, Guid id);

    Task<int> Count(Guid organizationId);

    Task<int> Count(Guid organizationId, TicketQuery query, Guid actorId);

    void Add(Ticket ticket);

    Task Save();
}

public interface ITicketAttributeDefinitions
{
    Task<IReadOnlyList<TicketAttributeDefinition>> For(Actor actor);
}
