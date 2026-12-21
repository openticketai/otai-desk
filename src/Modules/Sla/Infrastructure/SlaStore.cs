using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Sla.Application;
using OtaiDesk.Modules.Sla.Domain;

namespace OtaiDesk.Modules.Sla.Infrastructure;

public sealed class SlaStore(OtaiDeskDb db) : ISlaStore
{
    public Task<bool> IsInstalled() => db.PackageInstalls.AnyAsync(row => row.Id == PackageCatalog.Sla.Id);

    public Task<AppliedSla?> Current(Guid organizationId) =>
        db.Set<AppliedSla>().FirstOrDefaultAsync(row => row.OrganizationId == organizationId);

    public void Add(AppliedSla sla) => db.Set<AppliedSla>().Add(sla);

    public void Remove(AppliedSla sla) => db.Set<AppliedSla>().Remove(sla);

    public Task<SlaClock?> FindClock(Guid organizationId, Guid ticketId) =>
        db.Set<SlaClock>().FirstOrDefaultAsync(row => row.OrganizationId == organizationId && row.TicketId == ticketId);

    public void AddClock(SlaClock clock) => db.Set<SlaClock>().Add(clock);

    public Task Save() => db.SaveChangesAsync();
}
