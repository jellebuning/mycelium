using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IDeviceJobOverrideRepository
{
    Task<List<DeviceJobOverride>> GetByDeviceAsync(int deviceId, CancellationToken cancellationToken = default);

    Task<DeviceJobOverride?> GetAsync(int deviceId, string key, CancellationToken cancellationToken = default);

    Task AddAsync(DeviceJobOverride deviceOverride, CancellationToken cancellationToken = default);

    void Remove(DeviceJobOverride deviceOverride);
}
