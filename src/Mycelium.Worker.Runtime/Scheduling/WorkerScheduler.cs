using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Execution;

namespace Mycelium.Worker.Runtime.Scheduling;

/// <summary>
/// One trigger model for everything: fetch the definitions, run what is enabled on startup, on its interval
/// or on command. Modules without an implementation for this OS are reported unsupported and never run.
/// </summary>
public sealed class WorkerScheduler(
    IEnumerable<IWorkerModule> modules,
    IWorkerApi workerApi,
    IDeviceApiClient deviceApi,
    TimeProvider timeProvider,
    ILoggerFactory loggerFactory) : BackgroundService, ICommandDispatcher
{
    private readonly ModuleRunner _runner = new(workerApi, deviceApi, timeProvider, loggerFactory.CreateLogger<ModuleRunner>());
    private readonly ILogger _logger = loggerFactory.CreateLogger<WorkerScheduler>();
    private readonly TaskCompletionSource<IReadOnlyList<JobDefinitionDto>> _definitions = new(TaskCreationOptions.RunContinuationsAsynchronously);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IReadOnlyList<JobDefinitionDto> definitions;
        try
        {
            definitions = await workerApi.GetDefinitionsAsync(stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Offline start is deferred work: without definitions nothing runs.
            _logger.LogError(ex, "Could not fetch job definitions; nothing will run.");
            _definitions.TrySetResult([]);
            return;
        }

        _definitions.TrySetResult(definitions);
        var tasks = new List<Task>();

        foreach (var module in modules)
        {
            if (!module.IsSupported)
            {
                await ReportUnsupportedAsync(module, stoppingToken);
                continue;
            }

            var definition = definitions.FirstOrDefault(d => d.Key == module.Key);
            if (definition is null || !definition.Enabled)
            {
                continue;
            }

            if (definition.Triggers.HasFlag(JobTriggerType.Scheduled) && !CronSchedule.TryParse(definition.Cron, out _))
            {
                _logger.LogError("{Key} has an invalid cron expression '{Cron}'; the schedule is ignored.", module.Key, definition.Cron);
                definition = definition with { Triggers = definition.Triggers & ~JobTriggerType.Scheduled };
            }

            tasks.Add(RunModuleLoopAsync(module, definition, stoppingToken));
        }

        await Task.WhenAll(tasks);
    }

    public async Task RunCommandAsync(int runId, string jobKey, CancellationToken cancellationToken)
    {
        var definitions = await _definitions.Task.WaitAsync(cancellationToken);
        var module = modules.FirstOrDefault(m => m.Key == jobKey);
        var definition = definitions.FirstOrDefault(d => d.Key == jobKey);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var rejection = module is null ? "Unknown job."
            : !module.IsSupported ? "Not supported on this operating system."
            : definition is null || !definition.Enabled || !definition.Triggers.HasFlag(JobTriggerType.OnCommand) ? "The job is disabled or cannot be run on command."
            : null;

        if (rejection is not null)
        {
            await workerApi.ReportRunFailureAsync(jobKey, new JobRunEnvelopeDto(runId, JobRunStatus.Failed, now, now, rejection), cancellationToken);
            return;
        }

        await _runner.RunAsync(module!, definition!, runId, cancellationToken);
    }

    private async Task RunModuleLoopAsync(IWorkerModule module, JobDefinitionDto definition, CancellationToken ct)
    {
        try
        {
            if (definition.Triggers.HasFlag(JobTriggerType.OnStartup))
            {
                await _runner.RunAsync(module, definition, runId: null, ct);
            }

            if (!definition.Triggers.HasFlag(JobTriggerType.Scheduled))
            {
                return;
            }

            CronSchedule.TryParse(definition.Cron, out var schedule);
            while (!ct.IsCancellationRequested && schedule!.NextDelay(timeProvider) is { } delay)
            {
                await Task.Delay(delay, timeProvider, ct);
                await _runner.RunAsync(module, definition, runId: null, ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
    }

    private async Task ReportUnsupportedAsync(IWorkerModule module, CancellationToken ct)
    {
        try
        {
            await workerApi.ReportModuleStatusAsync(new ModuleStatusDto(module.Key, false, null, null, null), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Could not report {Key} as unsupported.", module.Key);
        }
    }
}
