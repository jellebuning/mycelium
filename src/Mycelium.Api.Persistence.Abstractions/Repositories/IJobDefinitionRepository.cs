using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

public interface IJobDefinitionRepository
{
    Task<List<JobDefinition>> GetByOrganisationAsync(int organisationId, CancellationToken cancellationToken = default);

    Task<JobDefinition?> GetAsync(int organisationId, string key, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<JobDefinition> definitions, CancellationToken cancellationToken = default);
}
