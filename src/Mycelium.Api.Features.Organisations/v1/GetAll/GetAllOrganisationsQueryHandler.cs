using Mediator;
using Mycelium.Api.Features.Organisations.v1.GetAll.Dto;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Organisations.v1.GetAll;

public sealed class GetAllOrganisationsQueryHandler(IOrganisationRepository organisations)
    : IQueryHandler<GetAllOrganisationsQuery, Result<List<OrganisationDto>>>
{
    public async ValueTask<Result<List<OrganisationDto>>> Handle(GetAllOrganisationsQuery query, CancellationToken cancellationToken)
    {
        var all = await organisations.GetAllWithUsersAndDevicesAsync(cancellationToken);

        return all
            .Select(o => new OrganisationDto
            {
                Id = o.Id,
                Hash = o.Hash,
                Users = o.Users.Select(u => new OrganisationUserDto { Id = u.Id, Email = u.Email }).ToList(),
                Devices = o.Devices.Select(d => new OrganisationDeviceDto { Id = d.Id, Name = d.Name, LastActive = d.LastActive }).ToList()
            })
            .ToList();
    }
}
