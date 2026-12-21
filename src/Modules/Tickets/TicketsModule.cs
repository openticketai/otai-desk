using Microsoft.EntityFrameworkCore;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Tickets.Api;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Infrastructure;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Tickets;

public sealed class TicketsModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<ITicketStore, TicketStore>();
        services.AddScoped<ITicketPrivacy, TicketPrivacy>();
        services.AddScoped<ITicketCatalog, TicketCatalog>();
        services.AddScoped<ITicketAttributeDefinitions, DeskServiceAttributeDefinitions>();
        services.AddScoped<TicketUseCases>();
        services.AddScoped<ITicketExamples, TicketExamples>();
        services.AddScoped<TicketDemoSeed>();
    }

    public void BuildModel(ModelBuilder model) => TicketModel.Build(model);

    public void MapEndpoints(IEndpointRouteBuilder api) => TicketEndpoints.Map(api);

    public async Task Seed(IServiceProvider services, bool seedDemo)
    {
        if (seedDemo)
        {
            await services.GetRequiredService<TicketDemoSeed>().Run();
        }
    }

    public IReadOnlyList<DeskNavLink> Navigation() =>
    [
        new("Tickets", "/tickets", DeskNavPlacement.Sidebar, Rights.ScreenTickets, 20),
    ];
}
