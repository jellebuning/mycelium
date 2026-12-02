namespace Mycelium.Api.Messaging.SignalR.Connections;

public sealed class DeviceConnectionTracker : IDeviceConnectionTracker
{
    private readonly Lock gate = new();
    private readonly Dictionary<int, HashSet<string>> connectionsByDevice = [];
    private readonly Dictionary<string, int> deviceByConnection = [];

    public void Add(int deviceId, string connectionId)
    {
        lock (gate)
        {
            if (deviceByConnection.TryGetValue(connectionId, out var existingDeviceId) && existingDeviceId != deviceId)
            {
                RemoveInternal(connectionId);
            }

            if (!connectionsByDevice.TryGetValue(deviceId, out var connections))
            {
                connections = [];
                connectionsByDevice[deviceId] = connections;
            }

            connections.Add(connectionId);
            deviceByConnection[connectionId] = deviceId;
        }
    }

    public void Remove(string connectionId)
    {
        lock (gate)
        {
            RemoveInternal(connectionId);
        }
    }

    public IReadOnlyList<string> GetConnections(int deviceId)
    {
        lock (gate)
        {
            return connectionsByDevice.TryGetValue(deviceId, out var connections) ? [.. connections] : [];
        }
    }

    private void RemoveInternal(string connectionId)
    {
        if (!deviceByConnection.Remove(connectionId, out var deviceId))
        {
            return;
        }

        if (connectionsByDevice.TryGetValue(deviceId, out var connections))
        {
            connections.Remove(connectionId);
            if (connections.Count == 0)
            {
                connectionsByDevice.Remove(deviceId);
            }
        }
    }
}
