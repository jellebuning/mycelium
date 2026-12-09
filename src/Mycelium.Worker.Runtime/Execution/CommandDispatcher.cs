using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Commands;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Runtime.Api;

namespace Mycelium.Worker.Runtime.Execution;

/// <summary>
/// Runs the job the API asked for. The API already checked that the job is enabled for commands; here only the device side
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
    public async Task RunCommandAsync(int runId, string jobKey, CancellationToken cancellationToken)
    {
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
