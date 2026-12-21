using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Views.Application;
using OtaiDesk.Modules.Views.Infrastructure;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Views;

public sealed class ViewsModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<IViewStore, ViewStore>();
        services.AddScoped<ViewUseCases>();
    }

    public void BuildModel(ModelBuilder model) => ViewSchema.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
    }

    public async Task Seed(IServiceProvider services, bool seedDemo)
    {
        await ViewSchema.Align(services.GetRequiredService<OtaiDeskDb>());
        await services.GetRequiredService<ViewUseCases>().EnsureStarters(DeskService.DefaultOrgId, DeskService.ApiActorId);
    }

    public IReadOnlyList<DeskNavLink> Navigation() => [];
}
