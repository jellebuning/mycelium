using System.Net.Http.Json;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Connectivity.Authentication;

namespace Mycelium.Worker.Connectivity.Api;

/// <summary>HTTP access to the API for the calling device. Builds the <c>devices/{id}/</c> url from the registered identity.</summary>
internal sealed class DeviceApiClient(HttpClient client, DeviceSession session) : IDeviceApiClient
{
    public async Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken) =>
        await client.GetFromJsonAsync<T>(DeviceUrl(path), WorkerJson.Options, cancellationToken);

    public async Task PutAsync<T>(string path, T body, CancellationToken cancellationToken)
    {
        var response = await client.PutAsJsonAsync(DeviceUrl(path), body, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task PostAsync<T>(string path, T body, CancellationToken cancellationToken)
    {
        var response = await client.PostAsJsonAsync(DeviceUrl(path), body, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private string DeviceUrl(string path) => $"api/v1/devices/{session.DeviceId}/{path}";
}
