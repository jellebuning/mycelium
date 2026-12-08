using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Connectivity.Api;

/// <summary>Typed HTTP client for the activity of the device itself: the heartbeat.</summary>
internal sealed class DeviceActivityClient(HttpClient httpClient, IDeviceIdentity device)
{
    public async Task PingAsync(CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsync($"{device.DeviceId}/ping", content: null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
