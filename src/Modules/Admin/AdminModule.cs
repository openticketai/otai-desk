using Microsoft.EntityFrameworkCore;
using OtaiDesk;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Infrastructure;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin;

public sealed class AdminModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<IAdminStore, AdminStore>();
        services.AddScoped<IOperationStore, OperationStore>();
        services.AddHttpClient<IUpdateRunner, HttpUpdateRunner>();
        services.AddScoped<AdminUseCases>();
        services.AddScoped<AdminExamples>();
        services.AddScoped<OperationUseCases>();
        services.AddHttpClient<IMicrosoftMailOAuth, MicrosoftMailOAuthClient>();
        services.AddScoped<IMicrosoftMailStore>(provider => new MicrosoftMailStore(
            provider.GetRequiredService<OtaiDeskDb>(),
            provider.GetRequiredService<OtaiDeskSettings>().SecretKey));
        services.AddScoped<MicrosoftMailUseCases>();
    }

    public void BuildModel(ModelBuilder model) => AdminSchema.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
    }

    public async Task Seed(IServiceProvider services, bool seedDemo)
    {
        var db = services.GetRequiredService<OtaiDeskDb>();
        await AdminSchema.Ensure(db);
        var settings = services.GetRequiredService<OtaiDeskSettings>();
        await services.GetRequiredService<AdminUseCases>().EnsureSignIn(DeskService.DefaultOrgId, settings.OidcAuthority, settings.OidcClientId);
    }

    public IReadOnlyList<DeskNavLink> Navigation() =>
    [
        new("Queues, roles, privileges", "/admin/access", DeskNavPlacement.Admin, Rights.ScreenAccess, 60),
        new("Email management", "/admin/email", DeskNavPlacement.Admin, Rights.ScreenEmail, 70),
        new("Notification management", "/admin/notifications", DeskNavPlacement.Admin, Rights.ScreenNotifications, 80),
        new("Ticket settings", "/admin/ticket-settings", DeskNavPlacement.Admin, Rights.ScreenTicketSettings, 90),
        new("Auth management", "/admin/auth", DeskNavPlacement.Admin, Rights.ScreenAuth, 100),
        new("Backups & restore", "/admin/backups", DeskNavPlacement.Admin, Rights.ScreenBackups, 110),
        new("Updates", "/admin/update", DeskNavPlacement.Admin, Rights.ScreenUpdates, 120),
    ];
}
