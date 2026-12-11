using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Commands;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;

namespace Mycelium.Worker.Runtime.Execution;

/// <summary>
/// Runs the job the API asked for, after claiming its run. The API already checked that the job is enabled for commands; here only the device side
/// can fail (not available on this OS, no definition, definitions not reachable), and that is reported as a failed run.
/// </summary>
internal sealed class CommandDispatcher(
    IEnumerable<IWorkerModule> modules,
    IJobDefinitionsApi definitionsApi,
    IJobRunsApi jobRunsApi,
    ModuleRunner runner,
    TimeProvider timeProvider,
    ILogger<CommandDispatcher> logger) : ICommandDispatcher
{
    // The command and the pending runs can name the same run at the same time. Claims go one at a time, so the second one sees the first.
    private readonly SemaphoreSlim _claimGate = new(1, 1);

    public async Task RunCommandAsync(int runId, string jobKey, CancellationToken cancellationToken)
    {
        if (!await ClaimAsync(runId, jobKey, cancellationToken))
        {
            logger.LogInformation("Run {RunId} of {Key} was claimed before, so it is not started again.", runId, jobKey);
            return;
        }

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

        await runner.RunAsync(module, definition, runId, cancellationToken);
    }

    public async Task RunPendingAsync(CancellationToken cancellationToken)
    {
        var pending = await jobRunsApi.GetPendingAsync(cancellationToken);
        await Task.WhenAll(pending.Select(run => RunCommandAsync(run.RunId, run.JobKey, cancellationToken)));
    }

    private async Task<bool> ClaimAsync(int runId, string jobKey, CancellationToken cancellationToken)
    {
        await _claimGate.WaitAsync(cancellationToken);
        try
        {
            return await jobRunsApi.ClaimAsync(jobKey, runId, cancellationToken);
        }
        finally
        {
            _claimGate.Release();
        }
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
            logger.LogError(ex, "Could not fetch the definition of {Key}.", jobKey);
            return (null, "The job definition could not be fetched.");
        }
    }
}
