using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class DiskCleanupRunRepository(AppDbContext dbContext) : IDiskCleanupRunRepository
{
    public async Task AddAsync(DiskCleanupRun run, CancellationToken cancellationToken = default) =>
        await dbContext.DiskCleanupRuns.AddAsync(run, cancellationToken);
}
