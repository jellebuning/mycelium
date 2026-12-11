using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ListJobDefinitions;

public sealed record ListJobDefinitionsQuery(int OrganisationId) : IQuery<Result<List<JobDefinitionDto>>>;
