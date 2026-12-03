using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Mycelium.Api.Messaging.SignalR.Connections;
using Mycelium.Api.Messaging.SignalR.Hubs;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Messaging.SignalR.UnitTests;

public sealed class DeviceMessageHubTests
{
    private DeviceConnectionTracker tracker = null!;
    private HubCallerContext hubCallerContext = null!;
    private DeviceMessageHub hub = null!;

    [SetUp]
    public void SetUp()
    {
        tracker = new DeviceConnectionTracker();
        hubCallerContext = Substitute.For<HubCallerContext>();
        hubCallerContext.ConnectionId.Returns("c1");
        hub = new DeviceMessageHub(tracker) { Context = hubCallerContext };
    }

    [TearDown]
    public void TearDown() => hub.Dispose();

    [Test]
    public async Task OnConnectedAsync_Device_RegistersTheConnectionForItsDeviceId()
    {
        hubCallerContext.User.Returns(CreatePrincipal("Device", "7"));

        await hub.OnConnectedAsync();

        Assert.That(tracker.GetConnections(7), Is.EqualTo(new[] { "c1" }));
    }

    [Test]
    public async Task OnConnectedAsync_User_IsNotTrackedAsADevice()
    {
        hubCallerContext.User.Returns(CreatePrincipal("User", "7"));

        await hub.OnConnectedAsync();

        Assert.That(tracker.GetConnections(7), Is.Empty);
    }

    [Test]
    public async Task OnConnectedAsync_DeviceWithoutAValidId_IsNotTracked()
    {
        hubCallerContext.User.Returns(CreatePrincipal("Device", "not-a-number"));

        await hub.OnConnectedAsync();

        Assert.That(tracker.GetConnections(0), Is.Empty);
    }

    [Test]
    public async Task OnDisconnectedAsync_RemovesTheConnection()
    {
        hubCallerContext.User.Returns(CreatePrincipal("Device", "7"));
        await hub.OnConnectedAsync();

        await hub.OnDisconnectedAsync(null);

        Assert.That(tracker.GetConnections(7), Is.Empty);
    }

    [Test]
    public void OnDisconnectedAsync_UnknownConnection_DoesNotThrow()
    {
        Assert.DoesNotThrowAsync(() => hub.OnDisconnectedAsync(null));
    }

    [Test]
    public void Hub_RequiresUserOrDeviceRole()
    {
        var attribute = typeof(DeviceMessageHub)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.That(attribute.Roles, Is.EqualTo("User,Device"));
    }

    private static ClaimsPrincipal CreatePrincipal(string role, string id) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.Role, role), new Claim("Id", id)], "test"));
}
