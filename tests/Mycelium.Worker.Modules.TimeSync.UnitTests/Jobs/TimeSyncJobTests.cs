using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.TimeSync.Abstractions.Synchronizing;
using Mycelium.Worker.Modules.TimeSync.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.TimeSync.UnitTests.Jobs;

public class TimeSyncJobTests
{
    private static JobContext Context(IDeviceApiClient api) => new(null, DateTime.UtcNow, api, TimeProvider.System);

    [Test]
    public void WithoutASynchronizer_IsUnsupported()
    {
        Assert.That(new TimeSyncJob().IsSupported, Is.False);
        Assert.That(new TimeSyncJob().Key, Is.EqualTo("time-sync"));
    }

    [Test]
    public async Task Run_SynchronizesAndReportsTheResult()
    {
        var synchronizer = Substitute.For<ITimeSynchronizer>();
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new TimeSyncJob(synchronizer).ExecuteAsync(Context(api), CancellationToken.None);

        Assert.That(error, Is.Null);
        await synchronizer.Received(1).SynchronizeAsync(Arg.Any<CancellationToken>());
        await api.Received(1).PostAsync("time-sync/result", Arg.Any<JobRunReportDto<TimeSyncResultDto>>(), Arg.Any<CancellationToken>());
    }
}
