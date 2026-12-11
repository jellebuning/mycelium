using Mediator;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Security.GetSecurityInformation;

public sealed class GetSecurityInformationQueryHandler(IDeviceRepository devices)
    : IQueryHandler<GetSecurityInformationQuery, Result<SecurityDto>>
{
    public async ValueTask<Result<SecurityDto>> Handle(GetSecurityInformationQuery query, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdWithSecurityAsync(query.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {query.DeviceId} was not found.");
        }

        return device.DeviceSecurity.ToDto();
    }
}
