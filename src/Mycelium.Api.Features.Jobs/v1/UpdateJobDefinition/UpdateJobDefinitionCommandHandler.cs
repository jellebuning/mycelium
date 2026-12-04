using Mediator;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.UpdateJobDefinition;

public sealed class UpdateJobDefinitionCommandHandler(
    IOrganisationRepository organisations,
    IJobDefinitionRepository definitions,
    JobDefinitionResolver resolver,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateJobDefinitionCommand, Result<JobDefinitionDto>>
{
    public async ValueTask<Result<JobDefinitionDto>> Handle(UpdateJobDefinitionCommand command, CancellationToken cancellationToken)
    {
        if (!await organisations.ExistsByIdAsync(command.OrganisationId, cancellationToken))
        {
            return Error.NotFound("Organisation.NotFound", $"Organisation with ID {command.OrganisationId} was not found.");
        }

        // Makes sure the defaults exist before one of them is changed.
        await resolver.GetOrganisationDefinitionsAsync(command.OrganisationId, cancellationToken);

        var definition = await definitions.GetAsync(command.OrganisationId, command.Key, cancellationToken);
        if (definition is null)
        {
            return Error.NotFound("Job.NotFound", $"Job '{command.Key}' does not exist.");
        }

        var request = command.Request;
        definition.Triggers = request.Triggers.ToTriggers();
        definition.Cron = request.Cron;
        definition.TimeoutSeconds = request.TimeoutSeconds;
        definition.Enabled = request.Enabled;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return definition.ToEffectiveDto(null);
    }
}
