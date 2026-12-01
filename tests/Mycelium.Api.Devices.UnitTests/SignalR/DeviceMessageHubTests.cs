using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Mycelium.Api.Devices.SignalR;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Devices.UnitTests.SignalR;

public sealed class DeviceMessageHubTests
{
    private HubCallerContext hubCallerContext = null!;
    private DeviceMessageHub hub = null!;

    [SetUp]
    public void SetUp()
    {
        UserHandler.ConnectedIds.Clear();
        hubCallerContext = Substitute.For<HubCallerContext>();
        hubCallerContext.ConnectionId.Returns("c1");
        hub = new DeviceMessageHub { Context = hubCallerContext };
    }

    [TearDown]
    public void TearDown()
    {
        hub.Dispose();
        UserHandler.ConnectedIds.Clear();
    }

    [Test]
    public async Task OnConnectedAsync_AddsConnectionId()
    {
        await hub.OnConnectedAsync();

        Assert.That(UserHandler.ConnectedIds, Does.Contain("c1"));
    }

    [Test]
    public async Task OnDisconnectedAsync_RemovesConnectionId()
    {
        await hub.OnConnectedAsync();

        await hub.OnDisconnectedAsync(null);

        Assert.That(UserHandler.ConnectedIds, Does.Not.Contain("c1"));
    }

    [Test]
    public void OnDisconnectedAsync_UnknownConnectionId_DoesNotThrow()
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
}
