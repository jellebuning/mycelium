using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Jobs;

namespace Mycelium.Worker.Runtime.UnitTests.TestSupport;

internal sealed class FakeJob(string key) : IJob
{
    public string Key { get; } = key;

    public int Runs { get; private set; }

    public Func<CancellationToken, Task<Error?>> OnRun { get; init; } = _ => Task.FromResult<Error?>(null);

    public Task<Error?> ExecuteAsync(JobContext context, CancellationToken cancellationToken)
    {
        Runs++;
        return OnRun(cancellationToken);
    }
}
