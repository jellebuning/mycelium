using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.RemoteAccess.Abstractions.Access;
using Mycelium.Worker.Modules.RemoteAccess.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.RemoteAccess.UnitTests.Jobs;

public class RemoteAccessJobTests
{
    private static JobContext Context(IDeviceApiClient api) => new(9, DateTime.UtcNow, api, TimeProvider.System);

    [Test]
    public void WithoutAService_IsUnsupported()
    {
        Assert.That(new RemoteAccessJob().IsSupported, Is.False);
        Assert.That(new RemoteAccessJob().Key, Is.EqualTo("remote-access"));
    }

    [Test]
    public async Task Run_ReportsTheConnectionId()
    {
        var service = Substitute.For<IRemoteAccessService>();
        service.Start().Returns(new ConnectionDetails { Id = "123 456 789" });
        var api = Substitute.For<IDeviceApiClient>();

        var error = await new RemoteAccessJob(service).ExecuteAsync(Context(api), CancellationToken.None);

        Assert.That(error, Is.Null);
        await api.Received(1).PostAsync("remote-access/result",
            Arg.Is<JobRunReportDto<RemoteAccessResultDto>>(r => r.Result.ConnectionId == "123 456 789" && r.RunId == 9), Arg.Any<CancellationToken>());
    }
}
