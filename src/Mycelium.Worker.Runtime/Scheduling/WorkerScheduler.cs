using Cronos;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Abstractions.Retry;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Execution;

namespace Mycelium.Worker.Runtime.Scheduling;

/// <summary>
/// Fetches the definitions and runs what is enabled on startup or on its cron schedule (commands go through
/// <see cref="CommandDispatcher"/>). Only registered modules run; a module without an implementation for this OS is simply not registered.
/// </summary>
internal sealed class WorkerScheduler(
    IEnumerable<IWorkerModule> modules,
    IJobDefinitionsApi definitionsApi,
    ModuleRunner runner,
    TimeProvider timeProvider,
    ILogger<WorkerScheduler> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IReadOnlyList<JobDefinitionDto> definitions;
        try
        {
            definitions = await FetchDefinitionsAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return;
        }

        var tasks = new List<Task>();
        foreach (var module in modules)
        {
            var definition = definitions.FirstOrDefault(d => d.Key == module.Key);
            if (definition is null || !definition.Enabled)
            {
                continue;
            }

            CronExpression? cron = null;
            if (definition.Triggers.HasFlag(JobTriggerType.Scheduled) && !TryParseCron(definition.Cron, out cron))
            {
                logger.LogError("{Key} has an invalid cron expression '{Cron}'; the schedule is ignored.", module.Key, definition.Cron);
            }

            tasks.Add(RunModuleLoopAsync(module, definition, cron, stoppingToken));
        }

        await Task.WhenAll(tasks);
    }

    /// <summary>Retries until the API answers, because nothing can run without definitions: 1 second, doubling up to 30 seconds.</summary>
    private async Task<IReadOnlyList<JobDefinitionDto>> FetchDefinitionsAsync(CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromSeconds(1);
        var maxDelay = TimeSpan.FromSeconds(30);
        while (true)
        {
            try
            {
                return await definitionsApi.GetDefinitionsAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning("Could not fetch job definitions: {Reason}. Retrying in {Delay}.", ex.Message, delay);
            }

            await Task.Delay(delay, timeProvider, cancellationToken);
            delay = ExponentialBackoff.Next(delay, maxDelay);
        }
    }

    private async Task RunModuleLoopAsync(IWorkerModule module, JobDefinitionDto definition, CronExpression? cron, CancellationToken ct)
    {
        try
        {
            if (definition.Triggers.HasFlag(JobTriggerType.OnStartup))
            {
                await runner.RunAsync(module, definition, runId: null, ct);
            }

            while (cron is not null && !ct.IsCancellationRequested)
            {
                // Cron is evaluated in the local time zone of the device.
                var now = timeProvider.GetUtcNow();
                if (cron.GetNextOccurrence(now, timeProvider.LocalTimeZone) is not { } next)
                {
                    return;
                }

                await Task.Delay(next - now, timeProvider, ct);
                await runner.RunAsync(module, definition, runId: null, ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
    }

    private static bool TryParseCron(string? cron, out CronExpression? expression)
    {
        expression = null;
        return !string.IsNullOrWhiteSpace(cron) && CronExpression.TryParse(cron, CronFormat.Standard, out expression);
    }
}
