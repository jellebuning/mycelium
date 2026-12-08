using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Jobs;

namespace Mycelium.Worker.Runtime.UnitTests.TestSupport;

internal sealed class FakeJob(string key) : IJob
{
    public string Key { get; } = key;

    public int Runs { get; private set; }

    public Func<CancellationToken, Task<object>> OnRun { get; init; } = _ => Task.FromResult<object>(new RestartResultDto());

    public Task<object> RunAsync(CancellationToken cancellationToken)
    {
        Runs++;
        return OnRun(cancellationToken);
    }
}
