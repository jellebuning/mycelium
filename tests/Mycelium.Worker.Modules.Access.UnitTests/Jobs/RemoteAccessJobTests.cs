using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Modules.Access.Abstractions.Access;
using Mycelium.Worker.Modules.Access.Jobs;
using NSubstitute;

namespace Mycelium.Worker.Modules.Access.UnitTests.Jobs;

public class RemoteAccessJobTests
{
    [Test]
    public void Key_MatchesTheCatalogKey()
    {
        Assert.That(new RemoteAccessJob(Substitute.For<IRemoteAccessService>()).Key, Is.EqualTo("remote-access"));
    }

    [Test]
    public async Task Run_ReturnsTheConnectionId()
    {
        var service = Substitute.For<IRemoteAccessService>();
        service.StartAsync(Arg.Any<CancellationToken>()).Returns(new ConnectionDetails { Id = "123 456 789" });

        var result = await new RemoteAccessJob(service).RunAsync(CancellationToken.None);

        Assert.That(result, Is.EqualTo(new RemoteAccessResultDto("123 456 789")));
    }
}
