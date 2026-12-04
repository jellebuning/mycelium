using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface ITimeSyncRunRepository : IJobRunRepository
{
    Task AddAsync(TimeSyncRun run, CancellationToken cancellationToken = default);

    Task<TimeSyncRun?> FindAsync(int deviceId, int runId, CancellationToken cancellationToken = default);
}
