using Microsoft.EntityFrameworkCore;
using OtaiDesk.Modules.Events.Api;
using OtaiDesk.Modules.Events.Application;
using OtaiDesk.Modules.Events.Contracts;
using OtaiDesk.Modules.Events.Infrastructure;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Events;

public sealed class EventsModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IWebhookLookup, DnsWebhookLookup>();
        services.AddSingleton<IWebhookPoster, WebhookPoster>();
        services.AddScoped<EventSchema>();
        services.AddScoped<IEventSubscriptionStore>(provider => new EventSubscriptionStore(provider.GetRequiredService<Data.OtaiDeskDb>(), provider.GetRequiredService<OtaiDeskSettings>().SecretKey));
        services.AddScoped<EventOutboxStore>();
        services.AddScoped<IEventOutboxStore>(provider => provider.GetRequiredService<EventOutboxStore>());
        services.AddScoped<IDeskEvents>(provider => provider.GetRequiredService<EventOutboxStore>());
        services.AddScoped<EventSubscriptionUseCases>();
        services.AddScoped<EventDispatcher>();
        services.AddHostedService<EventDispatchWorker>();
    }

    public void BuildModel(ModelBuilder model) => EventModel.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api) => EventEndpoints.Map(api);

    public async Task Seed(IServiceProvider services, bool seedDemo) => await services.GetRequiredService<EventSchema>().Ensure();

    public IReadOnlyList<DeskNavLink> Navigation() => [];
}
