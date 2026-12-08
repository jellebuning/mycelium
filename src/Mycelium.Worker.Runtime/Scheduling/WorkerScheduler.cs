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
/// One trigger model for everything: fetch the definitions, run what is enabled on startup, on its cron schedule
/// or on command. Only registered modules run; a module without an implementation for this OS is simply not registered.
/// </summary>
public sealed class WorkerScheduler(
    IEnumerable<IWorkerModule> modules,
    IJobDefinitionsApi definitionsApi,
    IModuleStatusApi moduleStatusApi,
    IJobRunsApi jobRunsApi,
    TimeProvider timeProvider,
    ILoggerFactory loggerFactory) : BackgroundService, ICommandDispatcher
{
    private readonly ModuleRunner _runner = new(modules, moduleStatusApi, jobRunsApi, timeProvider, loggerFactory.CreateLogger<ModuleRunner>());
    private readonly ILogger _logger = loggerFactory.CreateLogger<WorkerScheduler>();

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
                _logger.LogError("{Key} has an invalid cron expression '{Cron}'; the schedule is ignored.", module.Key, definition.Cron);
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
                _logger.LogWarning("Could not fetch job definitions: {Reason}. Retrying in {Delay}.", ex.Message, delay);
            }

            await Task.Delay(delay, timeProvider, cancellationToken);
            delay = ExponentialBackoff.Next(delay, maxDelay);
        }
    }

    public async Task RunCommandAsync(int runId, string jobKey, CancellationToken cancellationToken)
    {
        // The API already checked that the job is enabled for commands; here only the device side can fail.
        var module = modules.FirstOrDefault(m => m.Key == jobKey);
        var (definition, error) = module is null
            ? (null, "The job is not available on this device.")
            : await FindDefinitionAsync(jobKey, cancellationToken);

        if (module is null || definition is null)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            await jobRunsApi.ReportFailureAsync(jobKey, new JobRunEnvelopeDto(runId, JobRunStatus.Failed, now, now, error), cancellationToken);
            return;
        }

        await _runner.RunAsync(module, definition, runId, cancellationToken);
    }

    private async Task<(JobDefinitionDto? Definition, string? Error)> FindDefinitionAsync(string jobKey, CancellationToken cancellationToken)
    {
        try
        {
            var definition = (await definitionsApi.GetDefinitionsAsync(cancellationToken)).FirstOrDefault(d => d.Key == jobKey);
            return (definition, definition is null ? "The job has no definition." : null);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Could not fetch the definition of {Key}.", jobKey);
            return (null, "The job definition could not be fetched.");
        }
    }

    private async Task RunModuleLoopAsync(IWorkerModule module, JobDefinitionDto definition, CronExpression? cron, CancellationToken ct)
    {
        try
        {
            if (definition.Triggers.HasFlag(JobTriggerType.OnStartup))
            {
                await _runner.RunAsync(module, definition, runId: null, ct);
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
                await _runner.RunAsync(module, definition, runId: null, ct);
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
