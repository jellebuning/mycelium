using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class ModuleStatusRepository(AppDbContext dbContext) : IModuleStatusRepository
{
    public Task<List<ModuleStatus>> GetByDeviceAsync(int deviceId, CancellationToken cancellationToken = default) =>
        dbContext.ModuleStatuses.Where(status => status.DeviceId == deviceId).OrderBy(status => status.Key).ToListAsync(cancellationToken);

    public Task<ModuleStatus?> GetAsync(int deviceId, string key, CancellationToken cancellationToken = default) =>
        dbContext.ModuleStatuses.FirstOrDefaultAsync(status => status.DeviceId == deviceId && status.Key == key, cancellationToken);

    public async Task AddAsync(ModuleStatus status, CancellationToken cancellationToken = default) =>
        await dbContext.ModuleStatuses.AddAsync(status, cancellationToken);
}
