using OtaiDesk.Modules.Search.Contracts;

namespace OtaiDesk.Modules.Search.Infrastructure;

public sealed class SearchBootstrap(IServiceScopeFactory scopes) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ISearchIndex>().Ensure();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
