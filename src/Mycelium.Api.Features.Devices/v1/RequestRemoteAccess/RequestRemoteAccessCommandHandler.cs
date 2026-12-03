using Mediator;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.RequestRemoteAccess;

public sealed class RequestRemoteAccessCommandHandler(IDeviceRepository devices, IDeviceMessenger deviceMessenger, TimeProvider timeProvider)
    : ICommandHandler<RequestRemoteAccessCommand, Result<DeviceCommandDto>>
{
    public async ValueTask<Result<DeviceCommandDto>> Handle(RequestRemoteAccessCommand command, CancellationToken cancellationToken)
    {
        if (!await devices.ExistsByIdAsync(command.DeviceId, cancellationToken))
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var sent = await deviceMessenger.SendRemoteAccessRequestAsync(command.DeviceId, cancellationToken);
        if (!sent)
        {
            return Error.Conflict("Device.NotConnected", "Device is not connected");
        }

        return new DeviceCommandDto(command.DeviceId, timeProvider.GetUtcNow().UtcDateTime);
    }
}
