using Mediator;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.RequestRemoteAccess;

public sealed class RequestRemoteAccessHandler(IDeviceMessenger deviceMessenger, TimeProvider timeProvider)
    : ICommandHandler<RequestRemoteAccessCommand, Result<DeviceCommandDto>>
{
    public async ValueTask<Result<DeviceCommandDto>> Handle(RequestRemoteAccessCommand command, CancellationToken cancellationToken)
    {
        var sent = await deviceMessenger.SendRemoteAccessRequestAsync(command.DeviceId, cancellationToken);
        if (!sent)
        {
            return Error.Conflict("Device.NotConnected", "Device is not connected");
        }

        return new DeviceCommandDto(command.DeviceId, timeProvider.GetUtcNow().UtcDateTime);
    }
}
