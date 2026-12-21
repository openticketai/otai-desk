using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;

namespace OtaiDesk.Localization;

public sealed class WordingRefreshWorker(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var database = scope.ServiceProvider.GetRequiredService<OtaiDeskDb>();
                await scope.ServiceProvider.GetRequiredService<WordingShare>().Refresh(async () => await database.TextOverrides.AsNoTracking().ToListAsync(stoppingToken));
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception)
            {
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
