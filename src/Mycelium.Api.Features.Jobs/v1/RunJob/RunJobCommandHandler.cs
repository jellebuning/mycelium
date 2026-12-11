using Mediator;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using JobRunStartedDto = Mycelium.Contracts.Dto.Device.Jobs.JobRunStartedDto;
using JobTriggerType = Mycelium.Contracts.Dto.Device.Jobs.JobTriggerType;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.RunJob;

/// <summary>Starts a job on a device: creates the run, then sends the one generic command. Fails fast for an offline device.</summary>
public sealed class RunJobCommandHandler(
    IDeviceRepository devices,
    IEnumerable<IJobRunRepository> runRepositories,
    JobDefinitionResolver resolver,
    IDeviceMessenger messenger,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<RunJobCommand, Result<JobRunStartedDto>>
{
    public async ValueTask<Result<JobRunStartedDto>> Handle(RunJobCommand command, CancellationToken cancellationToken)
    {
        if (JobCatalog.Find(command.Key) is not { Kind: JobKind.Job })
        {
            return Error.NotFound("Job.NotFound", $"Job '{command.Key}' does not exist.");
        }

        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken);
        if (device is null)
        {
            return Error.NotFound("Device.NotFound", $"Device with ID {command.DeviceId} was not found.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (!device.IsOnline(now))
        {
            return Error.Conflict("Device.Offline", "Device is offline");
        }

        var definitions = await resolver.GetEffectiveDefinitionsAsync(device.OrganisationId, device.Id, cancellationToken);
        var definition = definitions.First(d => d.Key == command.Key);
        if (!definition.Enabled || !definition.Triggers.HasFlag(JobTriggerType.OnCommand))
        {
            return Error.Conflict("Job.NotRunnable", $"Job '{command.Key}' is disabled or cannot be run on command.");
        }

        var runs = runRepositories.FirstOrDefault(repository => repository.Key == command.Key);
        if (runs is null)
        {
            return Error.Conflict("Job.NotSupported", $"Job '{command.Key}' has no run history yet.");
        }

        if (await runs.HasActiveRunAsync(device.Id, cancellationToken))
        {
            return Error.Conflict("Job.AlreadyRunning", $"Job '{command.Key}' is already running on this device.");
        }

        var run = await runs.AddPendingAsync(device.Id, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var sent = await messenger.SendRunJobAsync(device.Id, new RunJobMessage(run.Id, command.Key), cancellationToken);
        if (!sent)
        {
            run.Status = JobRunStatus.Failed;
            run.CompletedAt = now;
            run.Error = "Device is not connected";
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Error.Conflict("Device.NotConnected", "Device is not connected");
        }

        return new JobRunStartedDto(run.Id, device.Id, command.Key, now);
    }
}
