using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using JobRunStatus = Mycelium.Api.Persistence.Entities.JobRunStatus;

namespace Mycelium.Api.Features.Jobs.v1.ReportRemoteAccessResult;

public sealed class ReportRemoteAccessResultCommandHandler(IDeviceRepository devices, IRemoteAccessRunRepository runs, IUnitOfWork unitOfWork)
    : ICommandHandler<ReportRemoteAccessResultCommand, Result<JobRunEnvelopeDto>>
{
    public async ValueTask<Result<JobRunEnvelopeDto>> Handle(ReportRemoteAccessResultCommand command, CancellationToken cancellationToken)
    {
        if (!await devices.ExistsByIdAsync(command.DeviceId, cancellationToken))
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var report = command.Report;
        RemoteAccessRun? run = null;

        // A command-triggered run already exists (Pending); startup and scheduled runs create theirs here.
        if (report.RunId is { } runId)
        {
            run = await runs.FindAsync(command.DeviceId, runId, cancellationToken);
            if (run is null)
            {
                return Error.NotFound("Run.NotFound", $"Run with ID {runId} was not found.");
            }
        }

        var isNew = run is null;
        run ??= new RemoteAccessRun { DeviceId = command.DeviceId };

        run.StartedAt = report.StartedAt;
        run.CompletedAt = report.CompletedAt;
        run.Status = JobRunStatus.Succeeded;
        run.Error = null;
        run.ConnectionId = report.Result.ConnectionId;

        if (isNew)
        {
            await runs.AddAsync(run, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new JobRunEnvelopeDto(run.Id, Contracts.Dto.Device.Jobs.JobRunStatus.Succeeded, run.StartedAt, report.CompletedAt, null);
    }
}
