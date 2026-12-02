using Mediator;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DTO.Device.Disks;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateDisks;

public sealed class UpdateDisksHandler(IDeviceRepository devices, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<UpdateDisksCommand, Result<List<DiskDto>>>
{
    public async ValueTask<Result<List<DiskDto>>> Handle(UpdateDisksCommand command, CancellationToken cancellationToken)
    {
        var accessError = DeviceAccessGuard.Validate(httpContextAccessor.HttpContext?.User, command.DeviceId);
        if (accessError is not null)
        {
            return accessError;
        }

        var device = await devices.GetByIdWithDisksAsync(command.DeviceId, cancellationToken);

        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        device.ReportDisks(command.Disks
            .Select(disk => new DeviceDisk
            {
                Name = disk.Name,
                Size = disk.Size,
                IsOsDisk = disk.IsOsDisk,
                Used = disk.Used,
                HealthStatus = disk.HealthStatus
            })
            .ToList());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return device.Disks.Select(disk => disk.ToDto()).ToList();
    }
}
