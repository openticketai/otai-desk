using Microsoft.EntityFrameworkCore;
using OtaiDesk.Modules.Sla.Application;
using OtaiDesk.Modules.Sla.Contracts;
using OtaiDesk.Modules.Sla.Infrastructure;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Sla;

public sealed class SlaModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<ISlaStore, SlaStore>();
        services.AddScoped<SlaUseCases>();
        services.AddScoped<ISlaClocks>(provider => provider.GetRequiredService<SlaUseCases>());
    }

    public void BuildModel(ModelBuilder model) => SlaModel.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
    }

    public Task Seed(IServiceProvider services, bool seedDemo) => Task.CompletedTask;

    public IReadOnlyList<DeskNavLink> Navigation() => [];
}
