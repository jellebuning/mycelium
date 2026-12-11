using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IModuleStatusRepository
{
    Task<List<ModuleStatus>> GetByDeviceAsync(int deviceId, CancellationToken cancellationToken = default);

    Task<ModuleStatus?> GetAsync(int deviceId, string key, CancellationToken cancellationToken = default);

    Task AddAsync(ModuleStatus status, CancellationToken cancellationToken = default);
}
