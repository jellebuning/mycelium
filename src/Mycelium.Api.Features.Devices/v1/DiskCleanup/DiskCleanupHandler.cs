using Mediator;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.DiskCleanup;

public sealed class DiskCleanupHandler(IUserRepository users, IDeviceRepository devices, IDeviceMessenger deviceMessenger, TimeProvider timeProvider)
    : ICommandHandler<DiskCleanupCommand, Result<DeviceCommandDto>>
{
    private const int DefaultMinimumAgeHours = 24;
    private const int DefaultJournalRetentionDays = 7;

    public async ValueTask<Result<DeviceCommandDto>> Handle(DiskCleanupCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
        {
            return Error.NotFound("User.NotFound", $"User with ID {command.UserId} was not found.");
        }

        var device = await devices.GetByIdAndOrganisationIdAsync(command.DeviceId, user.OrganisationId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        if (!device.IsOnline(timeProvider.GetUtcNow().UtcDateTime))
        {
            return Error.Conflict("Device.Offline", "Device is offline");
        }

        var message = new DiskCleanupMessage(
            TimeSpan.FromHours(command.MinimumAgeHours ?? DefaultMinimumAgeHours),
            TimeSpan.FromDays(command.JournalRetentionDays ?? DefaultJournalRetentionDays));

        var sent = await deviceMessenger.SendDiskCleanupRequestAsync(device.Id, message, cancellationToken);

        if (!sent)
        {
            return Error.Conflict("Device.NotConnected", "Device is not connected");
        }

        return new DeviceCommandDto(device.Id, timeProvider.GetUtcNow().UtcDateTime);
    }
}
