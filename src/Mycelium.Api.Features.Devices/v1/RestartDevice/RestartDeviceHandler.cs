using Mediator;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.RestartDevice;

public sealed class RestartDeviceHandler(IDeviceMessenger deviceMessenger, TimeProvider timeProvider)
    : ICommandHandler<RestartDeviceCommand, Result<DeviceCommandDto>>
{
    public async ValueTask<Result<DeviceCommandDto>> Handle(RestartDeviceCommand command, CancellationToken cancellationToken)
    {
        var sent = await deviceMessenger.SendRestartRequestAsync(command.DeviceId, cancellationToken);
        if (!sent)
        {
            return Error.Conflict("Device.NotConnected", "Device is not connected");
        }

        return new DeviceCommandDto(command.DeviceId, timeProvider.GetUtcNow().UtcDateTime);
    }
}
