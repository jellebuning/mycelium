using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.Common;

/// <summary>Finds the definitions of an organisation (creating missing defaults from the catalog) and the effective ones per device.</summary>
public sealed class JobDefinitionResolver(
    IJobDefinitionRepository definitions,
    IDeviceJobOverrideRepository overrides,
    IUnitOfWork unitOfWork)
{
    public async Task<List<JobDefinition>> GetOrganisationDefinitionsAsync(int organisationId, CancellationToken cancellationToken)
    {
        var existing = await definitions.GetByOrganisationAsync(organisationId, cancellationToken);
        var missing = JobCatalog.Entries
            .Where(entry => existing.All(definition => definition.Key != entry.Key))
            .Select(entry => new JobDefinition
            {
                OrganisationId = organisationId,
                Key = entry.Key,
                Kind = entry.Kind,
                Triggers = entry.Triggers,
                Cron = entry.Cron,
                TimeoutSeconds = entry.TimeoutSeconds,
                Enabled = true
            })
            .ToList();

        if (missing.Count == 0)
        {
            return existing;
        }

        await definitions.AddRangeAsync(missing, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return existing.Concat(missing).OrderBy(definition => definition.Key).ToList();
    }

    public async Task<List<JobDefinitionDto>> GetEffectiveDefinitionsAsync(int organisationId, int deviceId, CancellationToken cancellationToken)
    {
        var organisationDefinitions = await GetOrganisationDefinitionsAsync(organisationId, cancellationToken);
        var deviceOverrides = await overrides.GetByDeviceAsync(deviceId, cancellationToken);

        return organisationDefinitions
            .Select(definition => definition.ToEffectiveDto(deviceOverrides.FirstOrDefault(o => o.Key == definition.Key)))
            .ToList();
    }
}
