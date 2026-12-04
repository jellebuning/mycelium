using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;
using Mycelium.Worker.Modules.Machine.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Jobs;

public class RestartJobTests
{
    private static JobContext Context() => new(7, DateTime.UtcNow);

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new RestartJob(Substitute.For<IDeviceRestarter>(), Substitute.For<IDeviceApiClient>(), TimeProvider.System).Key, Is.EqualTo("restart"));
    }

    [Test]
    public async Task Run_SchedulesTheRestartAndReportsTheResult()
    {
        var restarter = Substitute.For<IDeviceRestarter>();
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new RestartJob(restarter, api, TimeProvider.System).ExecuteAsync(Context(), CancellationToken.None);

        Assert.That(error, Is.Null);
        restarter.Received(1).ScheduleRestart();
        await api.Received(1).PostAsync("restart/result", Arg.Is<JobRunReportDto<RestartResultDto>>(r => r.RunId == 7), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Run_WhenSchedulingFails_ReportsNothing()
    {
        var restarter = Substitute.For<IDeviceRestarter>();
        restarter.When(r => r.ScheduleRestart()).Do(_ => throw new InvalidOperationException("denied"));
        var api = Substitute.For<IDeviceApiClient>();

        await Assert.ThatAsync(() => new RestartJob(restarter, api, TimeProvider.System).ExecuteAsync(Context(), CancellationToken.None), Throws.InvalidOperationException);
        await api.DidNotReceiveWithAnyArgs().PostAsync<JobRunReportDto<RestartResultDto>>(default!, default!, default);
    }
}
