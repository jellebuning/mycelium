using System.Net.Http.Json;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Connectivity.Api;

/// <summary>
/// HTTP access to the API for the calling device. The named client is configured with the <c>devices/{id}/</c>
/// base address once the device is registered, so paths here are relative. A client is created per request,
/// which is why this can be built before the device has registered.
/// </summary>
internal sealed class DeviceApiClient(IHttpClientFactory httpClientFactory) : IDeviceApiClient
{
    public const string HttpClientName = "Mycelium.Device";

    public async Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken) =>
        await CreateClient().GetFromJsonAsync<T>(path, WorkerJson.Options, cancellationToken);

    public async Task PutAsync<T>(string path, T body, CancellationToken cancellationToken)
    {
        var response = await CreateClient().PutAsJsonAsync(path, body, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task PostAsync<T>(string path, T body, CancellationToken cancellationToken)
    {
        var response = await CreateClient().PostAsJsonAsync(path, body, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private HttpClient CreateClient() => httpClientFactory.CreateClient(HttpClientName);
}
