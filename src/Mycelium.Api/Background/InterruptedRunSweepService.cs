using Mycelium.Api.Features.Jobs.Sweeping;

namespace Mycelium.Api.Background;

/// <summary>Runs <see cref="InterruptedRunSweep"/> on a timer so runs interrupted by a worker restart do not stay open.</summary>
public sealed class InterruptedRunSweepService(IServiceScopeFactory scopeFactory, TimeProvider timeProvider, ILogger<InterruptedRunSweepService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval, timeProvider);
        try
        {
            do
            {
                await SweepAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task SweepAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var swept = await scope.ServiceProvider.GetRequiredService<InterruptedRunSweep>().SweepAsync(cancellationToken);
            if (swept > 0)
            {
                logger.LogWarning("Failed {Count} interrupted job runs.", swept);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Sweeping interrupted job runs failed.");
        }
    }
}
