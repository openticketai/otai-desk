using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using OtaiDesk;
using OtaiDesk.Modules.Search.Api;
using OtaiDesk.Modules.Search.Application;
using OtaiDesk.Modules.Search.Contracts;
using OtaiDesk.Modules.Search.Infrastructure;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Search;

public sealed class SearchModule : IDeskModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddScoped<ISearchCorpus, DeskSearchCorpus>();
        services.AddScoped<SearchUseCases>();
        services.AddHttpClient<ISearchIndex, MeilisearchIndex>((provider, client) =>
        {
            var settings = provider.GetRequiredService<OtaiDeskSettings>();
            client.BaseAddress = new Uri(settings.MeiliUrl.TrimEnd('/') + "/");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.MeiliKey);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddHostedService<SearchBootstrap>();
    }

    public void BuildModel(ModelBuilder model)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder api) => SearchEndpoints.Map(api);

    public Task Seed(IServiceProvider services, bool seedDemo) => Task.CompletedTask;

    public IReadOnlyList<DeskNavLink> Navigation() => [];
}
