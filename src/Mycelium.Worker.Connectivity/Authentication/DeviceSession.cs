using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>
/// The device identity. Filled once at startup by <see cref="DeviceRegistrationService"/>; everything else
/// only reads the id and access token.
/// </summary>
internal sealed class DeviceSession(
    CredentialStore credentials,
    ConnectivityOptions options,
    IHttpClientFactory httpClientFactory,
    ILogger<DeviceSession> logger)
{
    public const string AnonymousClientName = "Mycelium.Anonymous";

    public int DeviceId => credentials.Current?.Id ?? throw new InvalidOperationException("The device is not registered yet.");

    public string AccessToken => credentials.Current?.AccessToken ?? throw new InvalidOperationException("The device is not registered yet.");

    /// <summary>Loads the stored credentials, or registers the device, retrying until the API accepts it.</summary>
    public async Task RegisterAsync(CancellationToken cancellationToken)
    {
        var token = await credentials.LoadAsync();
        while (token is null)
        {
            token = await TryRegisterAsync(cancellationToken);
            if (token is null)
            {
                await Task.Delay(options.RegistrationRetryDelay, cancellationToken);
            }
        }

        await credentials.SaveAsync(token);
    }

    private async Task<DeviceTokenResponse?> TryRegisterAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var client = httpClientFactory.CreateClient(AnonymousClientName);
            var request = new RegisterDeviceRequest { OrganisationHash = options.OrganisationHash, Name = options.DeviceName };
            var response = await client.PostAsJsonAsync("api/v1/devices/register", request, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<DeviceTokenResponse>(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to register device {Name}.", options.DeviceName);
            return null;
        }
    }
}
