using OtaiDesk.Modules.Sla.Domain;

namespace OtaiDesk.Modules.Sla.Application;

public interface ISlaStore
{
    Task<bool> IsInstalled();

    Task<AppliedSla?> Current(Guid organizationId);

    void Add(AppliedSla sla);

    void Remove(AppliedSla sla);

    Task<SlaClock?> FindClock(Guid organizationId, Guid ticketId);

    void AddClock(SlaClock clock);

    Task Save();
}
