using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Worker.Runtime.Api;

/// <summary>The runs of this device on the API: which ones are waiting, and how they ended.</summary>
public interface IJobRunsApi
{
    /// <summary>Sends the typed result of a job run to <c>{key}/result</c>. The result is typed as <c>object</c> so its runtime type is serialized.</summary>
    Task ReportResultAsync(string key, JobRunReportDto<object> report, CancellationToken cancellationToken);

    /// <summary>Reports a run that ended without a result (failed, timed out).</summary>
    Task ReportFailureAsync(string key, JobRunEnvelopeDto envelope, CancellationToken cancellationToken);

    /// <summary>The recent runs the API created for this device that were never claimed, for example because the connection dropped as the command was sent.</summary>
    Task<List<RunJobMessage>> GetPendingAsync(CancellationToken cancellationToken);

    /// <summary>Claims a run before its job starts. False when the run was claimed before or has finished, so it must not start again.</summary>
    Task<bool> ClaimAsync(string key, int runId, CancellationToken cancellationToken);
}
