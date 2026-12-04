using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Modules;

namespace Mycelium.Worker.Abstractions.Jobs;

/// <summary>Work with a run: triggered on startup, on an interval or by a command, with a stored typed result.</summary>
public interface IJob : IWorkerModule
{
    /// <summary>Runs the job and sends its typed result to the API. Returns the error when the run failed, otherwise null.</summary>
    Task<Error?> ExecuteAsync(JobContext context, CancellationToken cancellationToken);
}
