using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;
using Mycelium.Worker.Modules.Machine.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Jobs;

public class TimeSyncJobTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new TimeSyncJob(Substitute.For<ITimeSynchronizer>()).Key, Is.EqualTo("time-sync"));
    }

    [Test]
    public async Task Run_SynchronizesAndReturnsTheResult()
    {
        var synchronizer = Substitute.For<ITimeSynchronizer>();

        var result = await new TimeSyncJob(synchronizer).RunAsync(CancellationToken.None);

        Assert.That(result, Is.InstanceOf<TimeSyncResultDto>());
        await synchronizer.Received(1).SynchronizeAsync(Arg.Any<CancellationToken>());
    }
}
