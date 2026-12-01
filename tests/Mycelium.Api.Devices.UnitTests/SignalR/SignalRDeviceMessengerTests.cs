using Microsoft.AspNetCore.SignalR;
using Mycelium.Api.Devices.SignalR;
using Mycelium.Common.SignalR;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Devices.UnitTests.SignalR;

public sealed class SignalRDeviceMessengerTests
{
    private IDeviceMessageHub client = null!;
    private SignalRDeviceMessenger messenger = null!;

    [SetUp]
    public void SetUp()
    {
        UserHandler.ConnectedIds.Clear();
        UserHandler.ConnectedIds.Add("c1");
        client = Substitute.For<IDeviceMessageHub>();
        var hubContext = Substitute.For<IHubContext<DeviceMessageHub, IDeviceMessageHub>>();
        hubContext.Clients.Client("c1").Returns(client);
        messenger = new SignalRDeviceMessenger(hubContext);
    }

    [TearDown]
    public void TearDown()
    {
        UserHandler.ConnectedIds.Clear();
    }

    [Test]
    public async Task SendSecurityScanRequestAsync_SendsSecurityScanMessage()
    {
        await messenger.SendSecurityScanRequestAsync(1);

        await client.Received(1).SecurityScanMessage(Arg.Any<SecurityScanMessage>());
    }

    [Test]
    public async Task SendRestartRequestAsync_SendsRestartDeviceMessage()
    {
        await messenger.SendRestartRequestAsync(1);

        await client.Received(1).RestartDeviceMessage(Arg.Any<RestartDeviceMessage>());
    }

    [Test]
    public async Task SendRemoteAccessRequestAsync_SendsRemoteAccessMessage()
    {
        client.RemoteAccessMessage(Arg.Any<RemoteAccessMessage>())
            .Returns(Task.FromResult(new RemoteAccessResponseMessage("c1")));

        await messenger.SendRemoteAccessRequestAsync(1);

        await client.Received(1).RemoteAccessMessage(Arg.Any<RemoteAccessMessage>());
    }
}

