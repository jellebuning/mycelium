using Mediator;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;

public sealed class ReportDiskCleanupResultHandler(IDeviceRepository devices, IDiskCleanupRunRepository runs, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<ReportDiskCleanupResultCommand, Result<DiskCleanupRunDto>>
{
    public async ValueTask<Result<DiskCleanupRunDto>> Handle(ReportDiskCleanupResultCommand command, CancellationToken cancellationToken)
    {
        var accessError = DeviceAccessGuard.Validate(httpContextAccessor.HttpContext?.User, command.DeviceId);
        if (accessError is not null)
        {
            return accessError;
        }

        var deviceExists = await devices.ExistsByIdAsync(command.DeviceId, cancellationToken);
        if (!deviceExists)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var targets = command.Report.Targets
            .Select(target => new DiskCleanupRunTarget
            {
                Target = target.Target,
                BytesFreed = target.BytesFreed,
                FilesDeleted = target.FilesDeleted,
                FilesSkipped = target.FilesSkipped
            })
            .ToList();
        var run = DiskCleanupRun.Record(command.DeviceId, command.Report.StartedAt, command.Report.CompletedAt, targets, command.Report.Errors);

        await runs.AddAsync(run, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return run.ToDto();
    }
}
