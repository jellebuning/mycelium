using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Worker.Runtime.Api;

/// <summary>What the runtime needs from the API. Implemented by Connectivity.</summary>
public interface IWorkerApi
{
    Task<IReadOnlyList<JobDefinitionDto>> GetDefinitionsAsync(CancellationToken cancellationToken);

    Task ReportModuleStatusAsync(ModuleStatusDto status, CancellationToken cancellationToken);

    /// <summary>Sends the typed result of a job run to <c>{key}/result</c>. The result is typed as <c>object</c> so its runtime type is serialized.</summary>
    Task ReportRunResultAsync(string key, JobRunReportDto<object> report, CancellationToken cancellationToken);

    /// <summary>Reports a run that ended without a result (failed, timed out).</summary>
    Task ReportRunFailureAsync(string key, JobRunEnvelopeDto envelope, CancellationToken cancellationToken);
}
