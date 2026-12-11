using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class RemoteAccessRunRepository(AppDbContext dbContext) : IRemoteAccessRunRepository
{
    public string Key => "remote-access";

    public async Task AddAsync(RemoteAccessRun run, CancellationToken cancellationToken = default) =>
        await dbContext.RemoteAccessRuns.AddAsync(run, cancellationToken);

    public Task<RemoteAccessRun?> FindAsync(int deviceId, int runId, CancellationToken cancellationToken = default) =>
        dbContext.RemoteAccessRuns.FirstOrDefaultAsync(run => run.DeviceId == deviceId && run.Id == runId, cancellationToken);

    async Task<IJobRun> IJobRunRepository.AddPendingAsync(int deviceId, DateTime utcNow, CancellationToken cancellationToken)
    {
        var run = new RemoteAccessRun { DeviceId = deviceId, StartedAt = utcNow, Status = JobRunStatus.Pending };
        await AddAsync(run, cancellationToken);
        return run;
    }

    async Task<IJobRun?> IJobRunRepository.GetAsync(int deviceId, int runId, CancellationToken cancellationToken) =>
        await FindAsync(deviceId, runId, cancellationToken);

    Task<bool> IJobRunRepository.HasActiveRunAsync(int deviceId, CancellationToken cancellationToken) =>
        dbContext.RemoteAccessRuns.AnyAsync(run => run.DeviceId == deviceId && (run.Status == JobRunStatus.Pending || run.Status == JobRunStatus.Running), cancellationToken);

    async Task<List<IJobRun>> IJobRunRepository.GetUnfinishedAsync(DateTime startedBefore, CancellationToken cancellationToken)
    {
        var runs = await dbContext.RemoteAccessRuns
            .Where(run => (run.Status == JobRunStatus.Pending || run.Status == JobRunStatus.Running) && run.StartedAt < startedBefore)
            .ToListAsync(cancellationToken);

        return runs.Cast<IJobRun>().ToList();
    }

    async Task<List<IJobRun>> IJobRunRepository.GetPendingAsync(int deviceId, DateTime createdAfter, CancellationToken cancellationToken)
    {
        var runs = await dbContext.RemoteAccessRuns
            .Where(run => run.DeviceId == deviceId && run.Status == JobRunStatus.Pending && run.StartedAt > createdAfter)
            .ToListAsync(cancellationToken);

        return runs.Cast<IJobRun>().ToList();
    }
}
