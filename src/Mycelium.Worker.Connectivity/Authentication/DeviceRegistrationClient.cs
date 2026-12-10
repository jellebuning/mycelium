using System.Net;
using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Registration;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>Typed HTTP client for registering the device, and for asking the API whether stored credentials are still known to it.</summary>
internal sealed class DeviceRegistrationClient(HttpClient httpClient)
{
    public async Task<DeviceTokenResponse?> RegisterAsync(RegisterDeviceRequest request, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("register", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DeviceTokenResponse>(cancellationToken);
    }

    /// <summary>Whether the API still knows the device. A fresh database, for example, does not know the credentials of an earlier run.</summary>
    public async Task<bool> IsKnownAsync(int deviceId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsync($"{deviceId}/ping", content: null, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
