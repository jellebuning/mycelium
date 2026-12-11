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
    private static readonly RunJobMessage Message = new(5, "disk-cleanup");

    private IDeviceMessageHub targetClient = null!;
    private IDeviceMessageHub otherClient = null!;
    private DeviceConnectionTracker tracker = null!;
    private SignalRDeviceMessenger messenger = null!;

    [SetUp]
    public void SetUp()
    {
        targetClient = Substitute.For<IDeviceMessageHub>();
        otherClient = Substitute.For<IDeviceMessageHub>();
        var clients = Substitute.For<IHubClients<IDeviceMessageHub>>();
        clients.Clients(Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { "target" }))).Returns(targetClient);
        clients.Clients(Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { "other" }))).Returns(otherClient);
        var hubContext = Substitute.For<IHubContext<DeviceMessageHub, IDeviceMessageHub>>();
        hubContext.Clients.Returns(clients);

        tracker = new DeviceConnectionTracker();
        tracker.Add(1, "target");
        tracker.Add(2, "other");
        messenger = new SignalRDeviceMessenger(hubContext, tracker);
    }

    [Test]
    public async Task SendRunJobAsync_SendsOnlyToTheTargetDevice()
    {
        var sent = await messenger.SendRunJobAsync(1, Message);

        Assert.That(sent, Is.True);
        await targetClient.Received(1).RunJobMessage(Message);
        await otherClient.DidNotReceiveWithAnyArgs().RunJobMessage(default!);
    }

    [Test]
    public async Task SendRunJobAsync_DeviceWithoutAConnection_ReturnsFalseAndSendsNothing()
    {
        Assert.That(await messenger.SendRunJobAsync(99, Message), Is.False);

        await targetClient.DidNotReceiveWithAnyArgs().RunJobMessage(default!);
        await otherClient.DidNotReceiveWithAnyArgs().RunJobMessage(default!);
    }

    [Test]
    public async Task SendRunJobAsync_AfterTheDeviceDisconnected_ReturnsFalse()
    {
        tracker.Remove("target");

        Assert.That(await messenger.SendRunJobAsync(1, Message), Is.False);
    }
}
