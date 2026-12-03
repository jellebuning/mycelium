using Mediator;
using Mycelium.Api.Features.Organisations.v1.GetAll.Dto;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Organisations.v1.GetAll;

public sealed record GetAllOrganisationsQuery : IQuery<Result<List<OrganisationDto>>>;
