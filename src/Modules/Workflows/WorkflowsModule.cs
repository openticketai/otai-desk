using Microsoft.EntityFrameworkCore;
using OtaiDesk.Modules.Workflows.Application;
using OtaiDesk.Modules.Workflows.Infrastructure;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Workflows;

public sealed class WorkflowsModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<IWorkflowStore, WorkflowStore>();
        services.AddScoped<WorkflowUseCases>();
    }

    public void BuildModel(ModelBuilder model) => WorkflowModel.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
    }

    public Task Seed(IServiceProvider services, bool seedDemo) => Task.CompletedTask;

    public IReadOnlyList<DeskNavLink> Navigation() => [];
}
