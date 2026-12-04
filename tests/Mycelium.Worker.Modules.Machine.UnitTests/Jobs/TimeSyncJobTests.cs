using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;
using Mycelium.Worker.Modules.Machine.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Jobs;

public class TimeSyncJobTests
{
    private static JobContext Context() => new(null, DateTime.UtcNow);

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new TimeSyncJob(Substitute.For<ITimeSynchronizer>(), Substitute.For<IDeviceApiClient>(), TimeProvider.System).Key, Is.EqualTo("time-sync"));
    }

    [Test]
    public async Task Run_SynchronizesAndReportsTheResult()
    {
        var synchronizer = Substitute.For<ITimeSynchronizer>();
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new TimeSyncJob(synchronizer, api, TimeProvider.System).ExecuteAsync(Context(), CancellationToken.None);

        Assert.That(error, Is.Null);
        await synchronizer.Received(1).SynchronizeAsync(Arg.Any<CancellationToken>());
        await api.Received(1).PostAsync("time-sync/result", Arg.Any<JobRunReportDto<TimeSyncResultDto>>(), Arg.Any<CancellationToken>());
    }
}
