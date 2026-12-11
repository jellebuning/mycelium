namespace Mycelium.Worker.Abstractions.Jobs;

/// <summary>A job with a typed result. The base class only hands the result to the runtime as an object.</summary>
public abstract class Job<TResult> : IJob
    where TResult : notnull
{
    public abstract string Key { get; }

    public abstract Task<TResult> RunAsync(CancellationToken cancellationToken);

    async Task<object> IJob.RunAsync(CancellationToken cancellationToken) => await RunAsync(cancellationToken);
}
