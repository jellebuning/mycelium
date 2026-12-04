using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class DeviceJobOverrideRepository(AppDbContext dbContext) : IDeviceJobOverrideRepository
{
    public Task<List<DeviceJobOverride>> GetByDeviceAsync(int deviceId, CancellationToken cancellationToken = default) =>
        dbContext.DeviceJobOverrides.Where(deviceOverride => deviceOverride.DeviceId == deviceId).ToListAsync(cancellationToken);

    public Task<DeviceJobOverride?> GetAsync(int deviceId, string key, CancellationToken cancellationToken = default) =>
        dbContext.DeviceJobOverrides.FirstOrDefaultAsync(deviceOverride => deviceOverride.DeviceId == deviceId && deviceOverride.Key == key, cancellationToken);

    public async Task AddAsync(DeviceJobOverride deviceOverride, CancellationToken cancellationToken = default) =>
        await dbContext.DeviceJobOverrides.AddAsync(deviceOverride, cancellationToken);

    public void Remove(DeviceJobOverride deviceOverride) => dbContext.DeviceJobOverrides.Remove(deviceOverride);
}
