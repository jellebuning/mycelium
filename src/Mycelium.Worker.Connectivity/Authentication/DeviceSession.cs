using System.Net;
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

    /// <summary>
    /// Uses the stored credentials when the API still knows the device, and registers it otherwise (also when the API
    /// forgot it, e.g. after a database reset). Retries until the API is reachable.
    /// </summary>
    public async Task RegisterAsync(CancellationToken cancellationToken)
    {
        var token = await credentials.LoadAsync();
        var delay = options.RetryDelay;
        while (true)
        {
            if (token is null)
            {
                token = await TryRegisterAsync(cancellationToken);
                if (token is not null)
                {
                    await credentials.SaveAsync(token);
                    return;
                }
            }
            else
            {
                switch (await CheckStoredAsync(token, cancellationToken))
                {
                    case StoredCredentials.Known:
                        return;
                    case StoredCredentials.Unknown:
                        logger.LogWarning("The API does not know device {Id} any more, so it is registered again.", token.Id);
                        credentials.Forget();
                        token = null;
                        continue;
                }
            }

            await Task.Delay(delay, cancellationToken);
            delay = ExponentialBackoff.Next(delay, options.MaxRetryDelay);
        }
    }

    private async Task<StoredCredentials> CheckStoredAsync(DeviceTokenResponse stored, CancellationToken cancellationToken)
    {
        try
        {
            return await registrationClient.IsKnownAsync(stored.Id, cancellationToken) ? StoredCredentials.Known : StoredCredentials.Unknown;
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            // The token was expired and the API refused to refresh it: it does not know this device (or its refresh token).
            return StoredCredentials.Unknown;
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning("The API is not reachable, so the stored credentials of device {Id} cannot be checked: {Reason}. Retrying.", stored.Id, ex.Message);
            return StoredCredentials.Unreachable;
        }
    }

    private enum StoredCredentials { Known, Unknown, Unreachable }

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
