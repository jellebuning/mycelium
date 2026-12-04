using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;

namespace Mycelium.Worker.Runtime.UnitTests.TestSupport;

internal sealed class FakeCollector(string key) : ICollector
{
    public string Key { get; } = key;

    public int Runs { get; private set; }

    public Func<CancellationToken, Task> OnCollect { get; init; } = _ => Task.CompletedTask;

    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        Runs++;
        await OnCollect(cancellationToken);
    }
}
