using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Activity;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Connection.PingDevice;

public sealed class PingDeviceCommandHandler(IDeviceRepository devices, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : ICommandHandler<PingDeviceCommand, Result<DevicePingDto>>
{
    public async ValueTask<Result<DevicePingDto>> Handle(PingDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken);
        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        device.RecordPing(timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DevicePingDto(device.Id, device.LastActive);
    }
}
