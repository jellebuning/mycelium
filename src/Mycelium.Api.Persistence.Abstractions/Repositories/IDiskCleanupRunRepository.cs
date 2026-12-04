using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IDiskCleanupRunRepository
{
    Task AddAsync(DiskCleanupRun run, CancellationToken cancellationToken = default);

    Task<DiskCleanupRun?> GetWithTargetsAsync(int deviceId, int runId, CancellationToken cancellationToken = default);
}
