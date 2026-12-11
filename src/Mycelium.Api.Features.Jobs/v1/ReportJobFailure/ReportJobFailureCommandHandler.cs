using Mediator;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportJobFailure;

/// <summary>Records a run that ended without the job sending its typed result: failed, or timed out.</summary>
public sealed class ReportJobFailureCommandHandler(IDeviceRepository devices, IEnumerable<IJobRunRepository> runRepositories, IUnitOfWork unitOfWork)
    : ICommandHandler<ReportJobFailureCommand, Result<JobRunEnvelopeDto>>
{
    private const int MaxErrorLength = 2000;

    public async ValueTask<Result<JobRunEnvelopeDto>> Handle(ReportJobFailureCommand command, CancellationToken cancellationToken)
    {
        if (!await devices.ExistsByIdAsync(command.DeviceId, cancellationToken))
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var runs = runRepositories.FirstOrDefault(repository => repository.Key == command.Key);
        if (runs is null)
        {
            return Error.NotFound("Job.NotFound", $"Job '{command.Key}' has no run history.");
        }

        var envelope = command.Envelope;

        // A command-triggered run already exists; startup and scheduled runs create theirs on failure.
        IJobRun? run;
        if (envelope.RunId is { } runId)
        {
            run = await runs.GetAsync(command.DeviceId, runId, cancellationToken);
            if (run is null)
            {
                return Error.NotFound("Run.NotFound", $"Run with ID {runId} was not found.");
            }
        }
        else
        {
            run = await runs.AddPendingAsync(command.DeviceId, envelope.StartedAt, cancellationToken);
        }

        run.Status = envelope.Status.ToEntity();
        run.StartedAt = envelope.StartedAt;
        run.CompletedAt = envelope.CompletedAt;
        run.Error = envelope.Error is { Length: > MaxErrorLength } ? envelope.Error[..MaxErrorLength] : envelope.Error;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return envelope with { RunId = run.Id };
    }
}
