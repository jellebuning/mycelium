using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Repositories;

public sealed class JobDefinitionRepository(AppDbContext dbContext) : IJobDefinitionRepository
{
    public Task<List<JobDefinition>> GetByOrganisationAsync(int organisationId, CancellationToken cancellationToken = default) =>
        dbContext.JobDefinitions
            .Where(definition => definition.OrganisationId == organisationId)
            .OrderBy(definition => definition.Key)
            .ToListAsync(cancellationToken);

    public Task<JobDefinition?> GetAsync(int organisationId, string key, CancellationToken cancellationToken = default) =>
        dbContext.JobDefinitions.FirstOrDefaultAsync(definition => definition.OrganisationId == organisationId && definition.Key == key, cancellationToken);

    public Task AddRangeAsync(IEnumerable<JobDefinition> definitions, CancellationToken cancellationToken = default) =>
        dbContext.JobDefinitions.AddRangeAsync(definitions, cancellationToken);
}
