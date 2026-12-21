using OtaiDesk.Cache;
using OtaiDesk.Modules.Events.Application;

namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class EventDispatchWorker(IServiceScopeFactory scopes, IWorkSignal signals) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<EventDispatcher>().DeliverPending(stoppingToken);
                await signals.Wait(WorkSignals.Outbox, TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
