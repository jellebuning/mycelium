using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IDeviceRepository
{
    Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Device?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Device?> GetByIdWithInformationAsync(int id, CancellationToken cancellationToken = default);

    Task<Device?> GetByIdWithDisksAsync(int id, CancellationToken cancellationToken = default);

    Task<Device?> GetByIdWithSecurityAsync(int id, CancellationToken cancellationToken = default);

    Task<Device?> GetByIdWithSoftwareAsync(int id, CancellationToken cancellationToken = default);

    Task<Device?> GetByIdAndOrganisationIdAsync(int id, int organisationId, CancellationToken cancellationToken = default);

    Task<List<Device>> GetByOrganisationIdAsync(int organisationId, CancellationToken cancellationToken = default);
}
