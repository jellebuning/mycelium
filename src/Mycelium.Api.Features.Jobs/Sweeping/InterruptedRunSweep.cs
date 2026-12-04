using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Features.Jobs.Sweeping;

/// <summary>
/// Fails runs that never finished. A worker that restarts mid-run never reports back, so a run that is still
/// Pending or Running well past its timeout was interrupted. The grace period covers per-device timeout overrides
/// and the time a worker needs to report a timeout itself.
/// </summary>
public sealed class InterruptedRunSweep(IEnumerable<IJobRunRepository> runRepositories, IUnitOfWork unitOfWork, TimeProvider timeProvider)
{
    public static readonly TimeSpan GracePeriod = TimeSpan.FromMinutes(5);

    public const string InterruptedError = "The run was interrupted before it finished.";

    /// <summary>Marks interrupted runs as failed and returns how many there were.</summary>
    public async Task<int> SweepAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var swept = 0;

        foreach (var runs in runRepositories)
        {
            var timeout = TimeSpan.FromSeconds(JobCatalog.Find(runs.Key)?.TimeoutSeconds ?? 0);
            foreach (var run in await runs.GetUnfinishedAsync(now - timeout - GracePeriod, cancellationToken))
            {
                run.Status = JobRunStatus.Failed;
                run.CompletedAt = now;
                run.Error = InterruptedError;
                swept++;
            }
        }

        if (swept > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return swept;
    }
}
