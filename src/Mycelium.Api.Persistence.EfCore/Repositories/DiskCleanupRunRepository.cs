using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class DiskCleanupRunRepository(AppDbContext dbContext) : IDiskCleanupRunRepository, IJobRunRepository
{
    public string Key => "disk-cleanup";

    public async Task AddAsync(DiskCleanupRun run, CancellationToken cancellationToken = default) =>
        await dbContext.DiskCleanupRuns.AddAsync(run, cancellationToken);

    public Task<DiskCleanupRun?> GetWithTargetsAsync(int deviceId, int runId, CancellationToken cancellationToken = default) =>
        dbContext.DiskCleanupRuns
            .Include(run => run.Targets)
            .FirstOrDefaultAsync(run => run.DeviceId == deviceId && run.Id == runId, cancellationToken);

    async Task<IJobRun> IJobRunRepository.AddPendingAsync(int deviceId, DateTime utcNow, CancellationToken cancellationToken)
    {
        var run = new DiskCleanupRun { DeviceId = deviceId, StartedAt = utcNow, Status = JobRunStatus.Pending };
        await AddAsync(run, cancellationToken);
        return run;
    }

    async Task<IJobRun?> IJobRunRepository.GetAsync(int deviceId, int runId, CancellationToken cancellationToken) =>
        await dbContext.DiskCleanupRuns.FirstOrDefaultAsync(run => run.DeviceId == deviceId && run.Id == runId, cancellationToken);

    Task<bool> IJobRunRepository.HasActiveRunAsync(int deviceId, CancellationToken cancellationToken) =>
        dbContext.DiskCleanupRuns.AnyAsync(run => run.DeviceId == deviceId && (run.Status == JobRunStatus.Pending || run.Status == JobRunStatus.Running), cancellationToken);

    async Task<List<IJobRun>> IJobRunRepository.GetUnfinishedAsync(DateTime startedBefore, CancellationToken cancellationToken)
    {
        var runs = await dbContext.DiskCleanupRuns
            .Where(run => (run.Status == JobRunStatus.Pending || run.Status == JobRunStatus.Running) && run.StartedAt < startedBefore)
            .ToListAsync(cancellationToken);

        return runs.Cast<IJobRun>().ToList();
    }

    async Task<List<IJobRun>> IJobRunRepository.GetPendingAsync(int deviceId, DateTime createdAfter, CancellationToken cancellationToken)
    {
        var runs = await dbContext.DiskCleanupRuns
            .Where(run => run.DeviceId == deviceId && run.Status == JobRunStatus.Pending && run.StartedAt > createdAfter)
            .ToListAsync(cancellationToken);

        return runs.Cast<IJobRun>().ToList();
    }
}
