using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface ISecurityScanRunRepository : IJobRunRepository
{
    Task AddAsync(SecurityScanRun run, CancellationToken cancellationToken = default);

    Task<SecurityScanRun?> FindAsync(int deviceId, int runId, CancellationToken cancellationToken = default);
}
