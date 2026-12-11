using Mediator;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ListJobDefinitions;

public sealed class ListJobDefinitionsQueryHandler(IOrganisationRepository organisations, JobDefinitionResolver resolver)
    : IQueryHandler<ListJobDefinitionsQuery, Result<List<JobDefinitionDto>>>
{
    public async ValueTask<Result<List<JobDefinitionDto>>> Handle(ListJobDefinitionsQuery query, CancellationToken cancellationToken)
    {
        if (!await organisations.ExistsByIdAsync(query.OrganisationId, cancellationToken))
        {
            return Error.NotFound("Organisation.NotFound", $"Organisation with ID {query.OrganisationId} was not found.");
        }

        var definitions = await resolver.GetOrganisationDefinitionsAsync(query.OrganisationId, cancellationToken);
        return definitions.Select(definition => definition.ToEffectiveDto(null)).ToList();
    }
}
