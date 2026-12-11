using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.UpdateJobDefinition;

public sealed record UpdateJobDefinitionCommand(int OrganisationId, string Key, UpdateJobDefinitionRequest Request) : ICommand<Result<JobDefinitionDto>>;
