using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Jobs;

namespace Mycelium.Worker.Runtime.UnitTests.TestSupport;

internal sealed class FakeJob(string key, bool supported = true) : IJob
{
    public string Key { get; } = key;

    public bool IsSupported { get; } = supported;

    public int Runs { get; private set; }

    public Func<CancellationToken, Task<Error?>> OnRun { get; init; } = _ => Task.FromResult<Error?>(null);

    public Task<Error?> ExecuteAsync(JobContext context, CancellationToken cancellationToken)
    {
        Runs++;
        return OnRun(cancellationToken);
    }
}
