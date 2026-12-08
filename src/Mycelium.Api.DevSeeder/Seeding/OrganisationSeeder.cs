using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.DevSeeder.Seeding;

/// <summary>Makes sure the organisation with the given hash exists, so a development worker can register with it.</summary>
public sealed class OrganisationSeeder(IOrganisationRepository organisations, IUnitOfWork unitOfWork)
{
    /// <returns>True when the organisation was created, false when it already existed.</returns>
    public async Task<bool> SeedAsync(Guid hash, CancellationToken cancellationToken = default)
    {
        if (await organisations.GetByHashAsync(hash, cancellationToken) is not null)
        {
            return false;
        }

        await organisations.AddAsync(new Organisation { Hash = hash }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
