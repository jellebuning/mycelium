using Mediator;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.DTO.Device.Information;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.GetById;

public sealed class GetDeviceInformationHandler(IDeviceRepository devices)
    : IQueryHandler<GetDeviceInformationQuery, Result<InformationDto>>
{
    public async ValueTask<Result<InformationDto>> Handle(GetDeviceInformationQuery query, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdWithInformationAsync(query.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        return device.ToInformationDto();
    }
}
