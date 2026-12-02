using Microsoft.AspNetCore.SignalR;
using Mycelium.Api.Messaging.SignalR.Connections;
using Mycelium.Api.Messaging.SignalR.Hubs;
using Mycelium.Api.Messaging.SignalR.Messaging;
using Mycelium.Contracts.DeviceMessages;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Messaging.SignalR.UnitTests;

public sealed class SignalRDeviceMessengerTests
{
    private static readonly DiskCleanupMessage CleanupMessage = new(TimeSpan.FromHours(24), TimeSpan.FromDays(7));

    private IDeviceMessageHub targetClient = null!;
    private IDeviceMessageHub otherClient = null!;
    private IHubClients<IDeviceMessageHub> clients = null!;
    private DeviceConnectionTracker tracker = null!;
    private SignalRDeviceMessenger messenger = null!;

    [SetUp]
    public void SetUp()
    {
        targetClient = Substitute.For<IDeviceMessageHub>();
        otherClient = Substitute.For<IDeviceMessageHub>();
        clients = Substitute.For<IHubClients<IDeviceMessageHub>>();
        clients.Clients(Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { "target" }))).Returns(targetClient);
        clients.Client("target").Returns(targetClient);
        clients.Client("other").Returns(otherClient);
        clients.Clients(Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { "other" }))).Returns(otherClient);
        var hubContext = Substitute.For<IHubContext<DeviceMessageHub, IDeviceMessageHub>>();
        hubContext.Clients.Returns(clients);

        tracker = new DeviceConnectionTracker();
        tracker.Add(1, "target");
        tracker.Add(2, "other");
        messenger = new SignalRDeviceMessenger(hubContext, tracker);
    }

    [Test]
    public async Task SendSecurityScanRequestAsync_SendsOnlyToTheTargetDevice()
    {
        var sent = await messenger.SendSecurityScanRequestAsync(1);

        Assert.That(sent, Is.True);
        await targetClient.Received(1).SecurityScanMessage(Arg.Any<SecurityScanMessage>());
        await otherClient.DidNotReceiveWithAnyArgs().SecurityScanMessage(default!);
    }

    [Test]
    public async Task SendRestartRequestAsync_SendsOnlyToTheTargetDevice()
    {
        var sent = await messenger.SendRestartRequestAsync(2);

        Assert.That(sent, Is.True);
        await otherClient.Received(1).RestartDeviceMessage(Arg.Any<RestartDeviceMessage>());
        await targetClient.DidNotReceiveWithAnyArgs().RestartDeviceMessage(default!);
    }

    [Test]
    public async Task SendDiskCleanupRequestAsync_SendsTheMessageToTheTargetDevice()
    {
        var sent = await messenger.SendDiskCleanupRequestAsync(1, CleanupMessage);

        Assert.That(sent, Is.True);
        await targetClient.Received(1).DiskCleanupMessage(CleanupMessage);
        await otherClient.DidNotReceiveWithAnyArgs().DiskCleanupMessage(default!);
    }

    [Test]
    public async Task SendRemoteAccessRequestAsync_SendsToTheTargetDevice()
    {
        targetClient.RemoteAccessMessage(Arg.Any<RemoteAccessMessage>())
            .Returns(Task.FromResult(new RemoteAccessResponseMessage("target")));

        var sent = await messenger.SendRemoteAccessRequestAsync(1);

        Assert.That(sent, Is.True);
        await targetClient.Received(1).RemoteAccessMessage(Arg.Any<RemoteAccessMessage>());
        await otherClient.DidNotReceiveWithAnyArgs().RemoteAccessMessage(default!);
    }

    [Test]
    public async Task Send_DeviceWithoutAConnection_ReturnsFalseAndSendsNothing()
    {
        Assert.That(await messenger.SendSecurityScanRequestAsync(99), Is.False);
        Assert.That(await messenger.SendRestartRequestAsync(99), Is.False);
        Assert.That(await messenger.SendDiskCleanupRequestAsync(99, CleanupMessage), Is.False);
        Assert.That(await messenger.SendRemoteAccessRequestAsync(99), Is.False);

        await targetClient.DidNotReceiveWithAnyArgs().SecurityScanMessage(default!);
        await otherClient.DidNotReceiveWithAnyArgs().RestartDeviceMessage(default!);
    }

    [Test]
    public async Task Send_AfterTheDeviceDisconnected_ReturnsFalse()
    {
        tracker.Remove("target");

        Assert.That(await messenger.SendRestartRequestAsync(1), Is.False);
    }
}
