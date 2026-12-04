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
    public async Task<bool> SendRunJobAsync(int deviceId, RunJobMessage message, CancellationToken cancellationToken = default)
    {
        var connectionIds = connectionTracker.GetConnections(deviceId);
        if (connectionIds.Count == 0)
        {
            return false;
        }

        await hubContext.Clients.Clients(connectionIds).RunJobMessage(message);
        return true;
    }
}
