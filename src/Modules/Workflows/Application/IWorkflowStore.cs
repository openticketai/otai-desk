using OtaiDesk.Modules.Workflows.Domain;

namespace OtaiDesk.Modules.Workflows.Application;

public interface IWorkflowStore
{
    Task<WorkflowPublication?> Active(Guid organizationId, string name);

    Task<WorkflowPublication?> Find(Guid organizationId, Guid id);

    void Add(WorkflowPublication publication);

    Task Save();
}
