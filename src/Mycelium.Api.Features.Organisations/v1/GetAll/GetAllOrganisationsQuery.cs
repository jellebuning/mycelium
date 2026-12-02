using Mediator;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Organisations.v1.GetAll;

public sealed record GetAllOrganisationsQuery : IQuery<Result<List<OrganisationDto>>>;
