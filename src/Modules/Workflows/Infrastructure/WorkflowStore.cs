using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Workflows.Application;
using OtaiDesk.Modules.Workflows.Domain;

namespace OtaiDesk.Modules.Workflows.Infrastructure;

public sealed class WorkflowStore(OtaiDeskDb db) : IWorkflowStore
{
    public Task<WorkflowPublication?> Active(Guid organizationId, string name) =>
        db.Set<WorkflowPublication>().FirstOrDefaultAsync(row => row.OrganizationId == organizationId && row.Name == name && row.Active);

    public Task<WorkflowPublication?> Find(Guid organizationId, Guid id) =>
        db.Set<WorkflowPublication>().FirstOrDefaultAsync(row => row.OrganizationId == organizationId && row.Id == id);

    public void Add(WorkflowPublication publication) => db.Set<WorkflowPublication>().Add(publication);

    public Task Save() => db.SaveChangesAsync();
}
