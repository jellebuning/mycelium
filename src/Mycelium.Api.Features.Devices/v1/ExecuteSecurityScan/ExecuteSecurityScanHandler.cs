using Mediator;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.ExecuteSecurityScan;

public sealed class ExecuteSecurityScanHandler(IDeviceMessenger deviceMessenger, TimeProvider timeProvider)
    : ICommandHandler<ExecuteSecurityScanCommand, Result<DeviceCommandDto>>
{
    public async ValueTask<Result<DeviceCommandDto>> Handle(ExecuteSecurityScanCommand command, CancellationToken cancellationToken)
    {
        var sent = await deviceMessenger.SendSecurityScanRequestAsync(command.DeviceId, cancellationToken);
        if (!sent)
        {
            return Error.Conflict("Device.NotConnected", "Device is not connected");
        }

        return new DeviceCommandDto(command.DeviceId, timeProvider.GetUtcNow().UtcDateTime);
    }
}
