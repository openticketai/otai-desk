using Microsoft.EntityFrameworkCore;
using OtaiDesk.Modules.Cmdb.Application;
using OtaiDesk.Modules.Cmdb.Contracts;
using OtaiDesk.Modules.Cmdb.Infrastructure;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Cmdb;

public sealed class CmdbModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<ICmdbStore, CmdbStore>();
        services.AddScoped<CmdbUseCases>();
        services.AddScoped<ICmdbCatalog>(provider => provider.GetRequiredService<CmdbUseCases>());
    }

    public void BuildModel(ModelBuilder model) => CmdbModel.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
    }

    public Task Seed(IServiceProvider services, bool seedDemo) => Task.CompletedTask;

    public IReadOnlyList<DeskNavLink> Navigation() => [];
}
