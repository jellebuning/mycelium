using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Registration;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>Typed HTTP client for registering the device. Anonymous: the device has no credentials yet.</summary>
internal sealed class DeviceRegistrationClient(HttpClient httpClient)
{
    public async Task<DeviceTokenResponse?> RegisterAsync(RegisterDeviceRequest request, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("register", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DeviceTokenResponse>(cancellationToken);
    }
}
