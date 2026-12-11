using Mycelium.Worker.Abstractions.Modules;

namespace Mycelium.Worker.Abstractions.Jobs;

/// <summary>
/// Does something on the device and returns its result. Implement <see cref="Job{TResult}"/> rather than this interface.
/// The runtime decides when the job runs, applies the timeout and posts the result to <c>{Key}/result</c>.
/// A failure is an exception.
/// </summary>
public interface IJob : IWorkerModule
{
    Task<object> RunAsync(CancellationToken cancellationToken);
}
