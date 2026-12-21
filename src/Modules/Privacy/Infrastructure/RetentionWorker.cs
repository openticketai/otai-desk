using OtaiDesk.Modules.Privacy.Application;

namespace OtaiDesk.Modules.Privacy.Infrastructure;

public sealed class RetentionWorker(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
                await scope.ServiceProvider.GetRequiredService<PrivacyUseCases>().ApplyAll(clock.GetUtcNow());
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception)
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}
