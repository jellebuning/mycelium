using Mediator;
using Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices.Dto;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices;

public sealed class GetAllDevicesQueryHandler(IUserRepository users, IDeviceRepository devices, TimeProvider timeProvider) : IQueryHandler<GetAllDevicesQuery, Result<DevicesResponse>>
{
    public async ValueTask<Result<DevicesResponse>> Handle(GetAllDevicesQuery query, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdWithOrganisationAsync(query.UserId, cancellationToken);

        if (user is null)
        {
            return Error.NotFound("User.NotFound", "User not found");
        }

        var organisationDevices = await devices.GetAllAsync(cancellationToken);
        var summaries = organisationDevices
            .Select(d => new DeviceSummaryDto
            {
                Id = d.Id,
                Name = d.Name,
                CreatedOn = d.CreatedOn,
                LastActive = d.LastActive
            })
            .ToList();

        return new DevicesResponse
        {
            OrganisationHash = user.Organisation.Hash,
            ActiveDevices = organisationDevices.Count(device => device.IsOnline(timeProvider.GetUtcNow().UtcDateTime)),
            TotalDevices = summaries.Count,
            Devices = summaries
        };
    }
}
