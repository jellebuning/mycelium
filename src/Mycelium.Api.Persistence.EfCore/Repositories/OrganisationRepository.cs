using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class OrganisationRepository(AppDbContext dbContext) : IOrganisationRepository
{
    public Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Organisations.AnyAsync(organisation => organisation.Id == id, cancellationToken);

    public Task<Organisation?> GetByHashAsync(Guid hash, CancellationToken cancellationToken = default) =>
        dbContext.Organisations.FirstOrDefaultAsync(organisation => organisation.Hash == hash, cancellationToken);

    public Task<List<Organisation>> GetAllWithUsersAndDevicesAsync(CancellationToken cancellationToken = default) =>
        dbContext.Organisations
            .Include(organisation => organisation.Users)
            .Include(organisation => organisation.Devices)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Organisation organisation, CancellationToken cancellationToken = default) =>
        await dbContext.Organisations.AddAsync(organisation, cancellationToken);
}
