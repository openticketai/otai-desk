namespace OtaiDesk.Modules.Events.Contracts;

public sealed record DeskEvent(string Type, string SubjectKind, Guid SubjectId, IReadOnlyDictionary<string, string> Data);

public interface IDeskEvents
{
    void Raise(Guid organizationId, DeskEvent notice, DateTimeOffset occurredAt);
}
