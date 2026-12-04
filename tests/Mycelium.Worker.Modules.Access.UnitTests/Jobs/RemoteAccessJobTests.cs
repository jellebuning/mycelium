using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Access.Abstractions.Access;
using Mycelium.Worker.Modules.Access.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Access.UnitTests.Jobs;

public class RemoteAccessJobTests
{
    private static JobContext Context() => new(9, DateTime.UtcNow);

    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new RemoteAccessJob(Substitute.For<IRemoteAccessService>(), Substitute.For<IDeviceApiClient>(), TimeProvider.System).Key, Is.EqualTo("remote-access"));
    }

    [Test]
    public async Task Run_ReportsTheConnectionId()
    {
        var service = Substitute.For<IRemoteAccessService>();
        service.Start().Returns(new ConnectionDetails { Id = "123 456 789" });
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new RemoteAccessJob(service, api, TimeProvider.System).ExecuteAsync(Context(), CancellationToken.None);

        Assert.That(error, Is.Null);
        await api.Received(1).PostAsync("remote-access/result",
            Arg.Is<JobRunReportDto<RemoteAccessResultDto>>(r => r.Result.ConnectionId == "123 456 789" && r.RunId == 9), Arg.Any<CancellationToken>());
    }
}
