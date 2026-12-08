using Microsoft.Extensions.Logging;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Retry;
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
    DeviceRegistrationClient registrationClient,
    ILogger<DeviceSession> logger) : IDeviceIdentity
{
    public int DeviceId => Current.Id;

    public string AccessToken => Current.AccessToken;

    private DeviceTokenResponse Current => credentials.Current ?? throw new InvalidOperationException("The device is not registered yet.");

    /// <summary>Loads the stored credentials, or registers the device, retrying until the API accepts it.</summary>
    public async Task RegisterAsync(CancellationToken cancellationToken)
    {
        var token = await credentials.LoadAsync();
        var delay = options.RegistrationRetryDelay;
        while (token is null)
        {
            token = await TryRegisterAsync(cancellationToken);
            if (token is null)
            {
                await Task.Delay(delay, cancellationToken);
                delay = ExponentialBackoff.Next(delay, options.RegistrationMaxRetryDelay);
            }
        }

        await credentials.SaveAsync(token);
    }

    private async Task<DeviceTokenResponse?> TryRegisterAsync(CancellationToken cancellationToken)
    {
        try
        {
            var request = new RegisterDeviceRequest { OrganisationHash = options.OrganisationHash, Name = options.DeviceName };
            return await registrationClient.RegisterAsync(request, cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is null)
        {
            logger.LogWarning("The API is not reachable, so device {Name} is not registered: {Reason}. Retrying.", options.DeviceName, ex.Message);
            return null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to register device {Name}.", options.DeviceName);
            return null;
        }
    }
}
