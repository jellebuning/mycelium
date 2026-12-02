using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Mycelium.Api.Messaging.SignalR.Connections;

namespace Mycelium.Api.Messaging.SignalR.Hubs;

[Authorize(Roles = "User,Device")]
public class DeviceMessageHub(IDeviceConnectionTracker connectionTracker) : Hub<IDeviceMessageHub>
{
    public override Task OnConnectedAsync()
    {
        var user = Context.User;
        if (user is not null && user.IsInRole("Device") && int.TryParse(user.FindFirst("Id")?.Value, out var deviceId))
        {
            connectionTracker.Add(deviceId, Context.ConnectionId);
        }

        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        connectionTracker.Remove(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
}
