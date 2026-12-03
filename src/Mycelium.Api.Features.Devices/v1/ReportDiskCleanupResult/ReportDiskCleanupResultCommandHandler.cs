using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;

public sealed class ReportDiskCleanupResultCommandHandler(IDeviceRepository devices, IDiskCleanupRunRepository runs, IUnitOfWork unitOfWork)
    : ICommandHandler<ReportDiskCleanupResultCommand, Result<DiskCleanupRunDto>>
{
    public async ValueTask<Result<DiskCleanupRunDto>> Handle(ReportDiskCleanupResultCommand command, CancellationToken cancellationToken)
    {
        var deviceExists = await devices.ExistsByIdAsync(command.DeviceId, cancellationToken);
        if (!deviceExists)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var run = new DiskCleanupRun
        {
            DeviceId = command.DeviceId,
            StartedAt = command.Report.StartedAt,
            CompletedAt = command.Report.CompletedAt,
            Targets = command.Report.Targets
                .Select(target => new DiskCleanupRunTarget
                {
                    Target = target.Target,
                    BytesFreed = target.BytesFreed,
                    FilesDeleted = target.FilesDeleted,
                    FilesSkipped = target.FilesSkipped,
                    Errors = target.Errors
                })
                .ToList()
        };

        await runs.AddAsync(run, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return run.ToDto();
    }
}
