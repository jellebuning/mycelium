namespace Mycelium.Worker.Abstractions.Api;

/// <summary>Typed access to the endpoints of the calling device. Paths are relative to <c>devices/{id}/</c>.</summary>
public interface IDeviceApiClient
{
    Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken);

    Task PutAsync<T>(string path, T body, CancellationToken cancellationToken);

    Task PostAsync<T>(string path, T body, CancellationToken cancellationToken);
}
