using Microsoft.AspNetCore.SignalR;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Messaging.SignalR.Connections;
using Mycelium.Api.Messaging.SignalR.Hubs;
using Mycelium.Contracts.DeviceMessages;

namespace Mycelium.Api.Messaging.SignalR.Messaging;

public class SignalRDeviceMessenger(
    IHubContext<DeviceMessageHub, IDeviceMessageHub> hubContext,
    IDeviceConnectionTracker connectionTracker)
    : IDeviceMessenger
{
    public Task<bool> SendSecurityScanRequestAsync(int deviceId, CancellationToken cancellationToken = default) =>
        SendAsync(deviceId, client => client.SecurityScanMessage(new SecurityScanMessage()));

    public Task<bool> SendRestartRequestAsync(int deviceId, CancellationToken cancellationToken = default) =>
        SendAsync(deviceId, client => client.RestartDeviceMessage(new RestartDeviceMessage()));

    public Task<bool> SendDiskCleanupRequestAsync(int deviceId, DiskCleanupMessage message, CancellationToken cancellationToken = default) =>
        SendAsync(deviceId, client => client.DiskCleanupMessage(message));

    public async Task<bool> SendRemoteAccessRequestAsync(int deviceId, CancellationToken cancellationToken = default)
    {
        var connectionId = connectionTracker.GetConnections(deviceId).FirstOrDefault();
        if (connectionId is null)
        {
            return false;
        }

        await hubContext.Clients.Client(connectionId).RemoteAccessMessage(new RemoteAccessMessage());
        return true;
    }

    private async Task<bool> SendAsync(int deviceId, Func<IDeviceMessageHub, Task> send)
    {
        var connectionIds = connectionTracker.GetConnections(deviceId);
        if (connectionIds.Count == 0)
        {
            return false;
        }

        await send(hubContext.Clients.Clients(connectionIds));
        return true;
    }
}
