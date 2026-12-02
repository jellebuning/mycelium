namespace Mycelium.Api.Messaging.SignalR.Connections;

public interface IDeviceConnectionTracker
{
    void Add(int deviceId, string connectionId);

    void Remove(string connectionId);

    IReadOnlyList<string> GetConnections(int deviceId);
}
