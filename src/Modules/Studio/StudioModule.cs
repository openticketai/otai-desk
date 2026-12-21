using Microsoft.EntityFrameworkCore;
using OtaiDesk.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Studio;

public sealed class StudioModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
    }

    public void BuildModel(ModelBuilder model)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
    }

    public Task Seed(IServiceProvider services, bool seedDemo) => Task.CompletedTask;

    public IReadOnlyList<DeskNavLink> Navigation() =>
    [
        new("OTAI Studio", "/studio/", DeskNavPlacement.Header, Rights.ScreenStudio, 10),
    ];
}
