using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;

namespace Mycelium.Worker.Runtime.Execution;

/// <summary>Runs a module once, with a timeout, and reports the outcome. Runs of the same module never overlap: a second one waits.</summary>
internal sealed class ModuleRunner(
    IEnumerable<IWorkerModule> modules,
    IModuleStatusApi moduleStatusApi,
    IJobRunsApi jobRunsApi,
    TimeProvider time,
    ILogger<ModuleRunner> logger)
{
    private readonly Dictionary<string, SemaphoreSlim> _gates = modules.ToDictionary(module => module.Key, _ => new SemaphoreSlim(1, 1));

    public async Task RunAsync(IWorkerModule module, JobDefinitionDto definition, int? runId, CancellationToken stoppingToken)
    {
        await _gates[module.Key].WaitAsync(stoppingToken);
        var startedAt = time.GetUtcNow().UtcDateTime;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(Math.Max(1, definition.TimeoutSeconds)), time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, timeout.Token);

        logger.LogInformation("{Key} started (run {RunId}).", module.Key, runId);
        try
        {
            object? result = null;
            if (module is ICollector collector)
            {
                await collector.CollectAsync(linked.Token);
            }
            else if (module is IJob job)
            {
                result = await job.RunAsync(linked.Token);
            }

            await ReportAsync(module, runId, startedAt, JobRunStatus.Succeeded, result, error: null, stoppingToken);
            logger.LogInformation("{Key} succeeded in {Duration:N0} ms.", module.Key, (time.GetUtcNow().UtcDateTime - startedAt).TotalMilliseconds);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The worker is stopping; the API sweep fails runs interrupted this way.
        }
        catch (Exception ex)
        {
            var timedOut = ex is OperationCanceledException && timeout.IsCancellationRequested;
            logger.LogError(ex, "{Key} {Outcome}.", module.Key, timedOut ? "timed out" : "failed");
            await ReportAsync(module, runId, startedAt, timedOut ? JobRunStatus.TimedOut : JobRunStatus.Failed, result: null,
                timedOut ? "The job exceeded its timeout." : ex.Message, stoppingToken);
        }
        finally
        {
            _gates[module.Key].Release();
        }
    }

    /// <summary>Collectors report a module status, jobs their result or failure. A report that cannot be sent is logged, never thrown.</summary>
    private async Task ReportAsync(IWorkerModule module, int? runId, DateTime startedAt, JobRunStatus status, object? result, string? error, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var succeeded = status == JobRunStatus.Succeeded;

        try
        {
            await (module switch
            {
                ICollector => moduleStatusApi.ReportAsync(new ModuleStatusDto(module.Key, true, succeeded ? now : null, succeeded ? null : now, error), ct),
                _ when result is not null => jobRunsApi.ReportResultAsync(module.Key, new JobRunReportDto<object>(runId, startedAt, now, result), ct),
                _ => jobRunsApi.ReportFailureAsync(module.Key, new JobRunEnvelopeDto(runId, status, startedAt, now, error), ct)
            });
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogError(ex, "Could not report the outcome of {Key} to the API.", module.Key);
        }
    }
}
