using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Worker.Runtime.Api;

/// <summary>Reports how a job run ended.</summary>
public interface IJobRunsApi
{
    /// <summary>Sends the typed result of a job run to <c>{key}/result</c>. The result is typed as <c>object</c> so its runtime type is serialized.</summary>
    Task ReportResultAsync(string key, JobRunReportDto<object> report, CancellationToken cancellationToken);

    /// <summary>Reports a run that ended without a result (failed, timed out).</summary>
    Task ReportFailureAsync(string key, JobRunEnvelopeDto envelope, CancellationToken cancellationToken);
}
