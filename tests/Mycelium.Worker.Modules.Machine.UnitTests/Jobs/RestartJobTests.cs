using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;
using Mycelium.Worker.Modules.Machine.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Jobs;

public class RestartJobTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new RestartJob(Substitute.For<IDeviceRestarter>()).Key, Is.EqualTo("restart"));
    }

    [Test]
    public async Task Run_SchedulesTheRestartAndReturnsTheResult()
    {
        var restarter = Substitute.For<IDeviceRestarter>();

        var result = await new RestartJob(restarter).RunAsync(CancellationToken.None);

        Assert.That(result, Is.InstanceOf<RestartResultDto>());
        restarter.Received(1).ScheduleRestart();
    }

    [Test]
    public void Run_WhenSchedulingFails_Throws()
    {
        var restarter = Substitute.For<IDeviceRestarter>();
        restarter.When(r => r.ScheduleRestart()).Do(_ => throw new InvalidOperationException("denied"));

        Assert.That(() => new RestartJob(restarter).RunAsync(CancellationToken.None), Throws.InvalidOperationException);
    }
}
