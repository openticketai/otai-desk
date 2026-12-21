using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Sla.Contracts;

public sealed record SlaClockView(
    string Name,
    DateTimeOffset ResponseDue,
    bool ResponseMet,
    DateTimeOffset UpdateDue,
    bool UpdateMet,
    DateTimeOffset SolutionDue,
    bool SolutionMet,
    string? Escalation);

public interface ISlaClocks
{
    Task Attach(Actor actor, Guid ticketId, DateTimeOffset openedAt);

    Task NoteReply(Actor actor, Guid ticketId, DateTimeOffset at, string senderType);

    Task NoteSolved(Actor actor, Guid ticketId, DateTimeOffset at, string status);

    Task<SlaClockView?> ForTicket(Actor actor, Guid ticketId, DateTimeOffset now);
}
