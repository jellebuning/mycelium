using Mediator;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.DTO.Device.Activity;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.PingDevice;

public sealed class PingDeviceHandler(IDeviceRepository devices, IUnitOfWork unitOfWork, TimeProvider timeProvider, IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<PingDeviceCommand, Result<DevicePingDto>>
{
    public async ValueTask<Result<DevicePingDto>> Handle(PingDeviceCommand command, CancellationToken cancellationToken)
    {
        var accessError = DeviceAccessGuard.Validate(httpContextAccessor.HttpContext?.User, command.DeviceId);
        if (accessError is not null)
        {
            return accessError;
        }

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
