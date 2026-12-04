using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Abstractions.Jobs;

/// <summary>
/// Base class of every job: implement <see cref="RunAsync"/> and return a <see cref="JobResult{T}"/>.
/// A success is sent to <see cref="ResultPath"/> together with the run envelope; the job itself only produces the result.
/// </summary>
public abstract class Job<TResult>(IDeviceApiClient api, TimeProvider clock) : IJob
{
    public abstract string Key { get; }

    /// <summary>The module's typed result endpoint, relative to <c>devices/{id}/</c>.</summary>
    protected abstract string ResultPath { get; }

    protected abstract Task<JobResult<TResult>> RunAsync(JobContext context, CancellationToken cancellationToken);

    public async Task<Error?> ExecuteAsync(JobContext context, CancellationToken cancellationToken)
    {
        var result = await RunAsync(context, cancellationToken);
        if (result.Value is not TResult value)
        {
            return result.Value as Error ?? Error.Failure("Job.NoResult", "The job returned no result.");
        }

        var report = new JobRunReportDto<TResult>(context.RunId, context.StartedAt, clock.GetUtcNow().UtcDateTime, value);
        await api.PostAsync(ResultPath, report, cancellationToken);
        return null;
    }
}
