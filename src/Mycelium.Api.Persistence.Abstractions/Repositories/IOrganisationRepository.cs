using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IOrganisationRepository
{
    Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Organisation?> GetByHashAsync(Guid hash, CancellationToken cancellationToken = default);

    Task<List<Organisation>> GetAllWithUsersAndDevicesAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Organisation organisation, CancellationToken cancellationToken = default);
}
