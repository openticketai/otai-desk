using Microsoft.EntityFrameworkCore;
using OtaiDesk;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Privacy.Api;
using OtaiDesk.Modules.Privacy.Application;
using OtaiDesk.Modules.Privacy.Infrastructure;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Privacy;

public sealed class PrivacyModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<IPrivacyStore, PrivacyStore>();
        services.AddSingleton<IErasureLedger>(provider => new FileErasureLedger(provider.GetRequiredService<OtaiDeskSettings>().ErasureDir));
        services.AddScoped<PrivacyUseCases>();
        services.AddHostedService<RetentionWorker>();
    }

    public void BuildModel(ModelBuilder model) => PrivacySchema.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api) => PrivacyEndpoints.Map(api);

    public async Task Seed(IServiceProvider services, bool seedDemo)
    {
        var db = services.GetRequiredService<Data.OtaiDeskDb>();
        await PrivacySchema.Ensure(db);
        var privacy = services.GetRequiredService<PrivacyUseCases>();
        await privacy.ApplyAll(services.GetRequiredService<TimeProvider>().GetUtcNow());
        await privacy.ApplyLedger();
    }

    public IReadOnlyList<DeskNavLink> Navigation() =>
    [
        new("Data retention", "/admin/retention", DeskNavPlacement.Admin, Rights.ScreenRetention, 130),
    ];
}
