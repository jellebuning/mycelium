using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IRestartRunRepository : IJobRunRepository
{
    Task AddAsync(RestartRun run, CancellationToken cancellationToken = default);

    Task<RestartRun?> FindAsync(int deviceId, int runId, CancellationToken cancellationToken = default);
}
