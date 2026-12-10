using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportDiskCleanupResult;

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

        var report = command.Report;
        DiskCleanupRun? run = null;

        // A command-triggered run already exists (Pending); startup and scheduled runs create theirs here.
        if (report.RunId is { } runId)
        {
            run = await runs.GetWithTargetsAsync(command.DeviceId, runId, cancellationToken);
            if (run is null)
            {
                return Error.NotFound("Run.NotFound", $"Run with ID {runId} was not found.");
            }
        }

        var isNew = run is null;
        run ??= new DiskCleanupRun { DeviceId = command.DeviceId };

        run.StartedAt = report.StartedAt;
        run.CompletedAt = report.CompletedAt;
        run.Status = JobRunStatus.Succeeded;
        run.Error = null;
        run.Targets = report.Result.Targets
            .Select(target => new DiskCleanupRunTarget
            {
                Target = target.Target,
                BytesFreed = target.BytesFreed,
                FilesDeleted = target.FilesDeleted,
                FilesSkipped = target.FilesSkipped,
                Errors = target.Errors
            })
            .ToList();

        if (isNew)
        {
            await runs.AddAsync(run, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return run.ToDto();
    }
}
