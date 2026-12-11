using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IRemoteAccessRunRepository : IJobRunRepository
{
    Task AddAsync(RemoteAccessRun run, CancellationToken cancellationToken = default);

    Task<RemoteAccessRun?> FindAsync(int deviceId, int runId, CancellationToken cancellationToken = default);
}
