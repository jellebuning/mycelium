using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;

namespace Mycelium.Worker.Runtime.Execution;

/// <summary>Runs a single module once: no overlap per key, a timeout, failure isolation and reporting.</summary>
internal sealed class ModuleRunner(
    IWorkerApi workerApi,
    IDeviceApiClient deviceApi,
    TimeProvider timeProvider,
    ILogger<ModuleRunner> logger)
{
    private readonly Dictionary<string, SemaphoreSlim> _locks = [];

    public async Task RunAsync(IWorkerModule module, JobDefinitionDto definition, int? runId, CancellationToken stoppingToken)
    {
        var gate = GetLock(module.Key);
        if (!await gate.WaitAsync(0, CancellationToken.None))
        {
            logger.LogInformation("Skipping {Key}: a run is already active.", module.Key);
            if (runId is not null)
            {
                var now = timeProvider.GetUtcNow().UtcDateTime;
                await ReportFailureAsync(module.Key, runId, JobRunStatus.Failed, now, "A run of this job is already active.", stoppingToken);
            }

            return;
        }

        var startedAt = timeProvider.GetUtcNow().UtcDateTime;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(Math.Max(1, definition.TimeoutSeconds)), timeProvider);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, timeout.Token);

        try
        {
            switch (module)
            {
                case ICollector collector:
                    await collector.CollectAsync(deviceApi, linked.Token);
                    await ReportStatusAsync(module.Key, success: true, error: null, stoppingToken);
                    break;

                case IJob job:
                    var error = await job.ExecuteAsync(new JobContext(runId, startedAt, deviceApi, timeProvider), linked.Token);
                    if (error is not null)
                    {
                        await ReportFailureAsync(module.Key, runId, JobRunStatus.Failed, startedAt, error.Description, stoppingToken);
                    }

                    break;
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The worker is stopping; the API sweep fails runs interrupted this way.
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested)
        {
            logger.LogWarning("{Key} timed out after {Seconds}s.", module.Key, definition.TimeoutSeconds);
            await FailAsync(module, runId, JobRunStatus.TimedOut, startedAt, "The job exceeded its timeout.", stoppingToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Key} failed.", module.Key);
            await FailAsync(module, runId, JobRunStatus.Failed, startedAt, ex.Message, stoppingToken);
        }
        finally
        {
            gate.Release();
        }
    }

    private Task FailAsync(IWorkerModule module, int? runId, JobRunStatus status, DateTime startedAt, string error, CancellationToken ct) =>
        module is ICollector
            ? ReportStatusAsync(module.Key, success: false, error, ct)
            : ReportFailureAsync(module.Key, runId, status, startedAt, error, ct);

    private async Task ReportStatusAsync(string key, bool success, string? error, CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var status = new ModuleStatusDto(key, true, success ? now : null, success ? null : now, error);
        await SafeAsync(() => workerApi.ReportModuleStatusAsync(status, ct), key);
    }

    private async Task ReportFailureAsync(string key, int? runId, JobRunStatus status, DateTime startedAt, string? error, CancellationToken ct)
    {
        var envelope = new JobRunEnvelopeDto(runId, status, startedAt, timeProvider.GetUtcNow().UtcDateTime, error);
        await SafeAsync(() => workerApi.ReportRunFailureAsync(key, envelope, ct), key);
    }

    private async Task SafeAsync(Func<Task> report, string key)
    {
        try
        {
            await report();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not report the outcome of {Key} to the API.", key);
        }
    }

    private SemaphoreSlim GetLock(string key)
    {
        lock (_locks)
        {
            if (!_locks.TryGetValue(key, out var gate))
            {
                _locks[key] = gate = new SemaphoreSlim(1, 1);
            }

            return gate;
        }
    }
}
