using Mediator;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ClaimJobRun;

/// <summary>
/// A worker claims a run before it starts the job: Pending becomes Running. A run that is no longer Pending was claimed
/// before, by the command or by an earlier start of the worker, and is not started again. Without this a job that stops
/// the worker itself (a restart) would run again every time the worker comes back.
/// </summary>
public sealed class ClaimJobRunCommandHandler(IEnumerable<IJobRunRepository> runRepositories, IUnitOfWork unitOfWork)
    : ICommandHandler<ClaimJobRunCommand, Result<RunJobMessage>>
{
    public async ValueTask<Result<RunJobMessage>> Handle(ClaimJobRunCommand command, CancellationToken cancellationToken)
    {
        var runs = runRepositories.FirstOrDefault(repository => repository.Key == command.Key);
        if (runs is null)
        {
            return Error.NotFound("Job.NotFound", $"Job '{command.Key}' has no run history.");
        }

        var run = await runs.GetAsync(command.DeviceId, command.RunId, cancellationToken);
        if (run is null)
        {
            return Error.NotFound("Run.NotFound", $"Run with ID {command.RunId} was not found.");
        }

        if (run.Status != JobRunStatus.Pending)
        {
            return Error.Conflict("Run.NotPending", "The run was already claimed or has finished.");
        }

        run.Status = JobRunStatus.Running;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RunJobMessage(run.Id, command.Key);
    }
}
