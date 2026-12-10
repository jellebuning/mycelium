using System.Text.Json;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>Holds the device credentials in memory and in credentials.json. Ported unchanged: plaintext at rest.</summary>
internal sealed class CredentialStore(ConnectivityOptions options)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    public DeviceTokenResponse? Current { get; private set; }

    public async Task<DeviceTokenResponse?> LoadAsync()
    {
        if (!File.Exists(options.CredentialsPath))
        {
            return null;
        }

        var content = await File.ReadAllTextAsync(options.CredentialsPath);
        return Current = JsonSerializer.Deserialize<DeviceTokenResponse>(content);
    }

    /// <summary>Forgets the credentials in memory, so nothing is sent with them. The file is replaced by the next <see cref="SaveAsync"/>.</summary>
    public void Forget() => Current = null;

    public async Task SaveAsync(DeviceTokenResponse credentials)
    {
        await _gate.WaitAsync();
        try
        {
            Current = credentials;
            await File.WriteAllTextAsync(options.CredentialsPath, JsonSerializer.Serialize(credentials));
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Gets new tokens for a call the API rejected as expired. Callers that were rejected at the same time share one
    /// refresh: the first asks the API, the others find the tokens already replaced and use those.
    /// </summary>
    public async Task<DeviceTokenResponse> RefreshAsync(
        string rejectedAccessToken,
        Func<DeviceTokenResponse, Task<TokenDto>> requestTokens,
        CancellationToken cancellationToken)
    {
        await _refreshGate.WaitAsync(cancellationToken);
        try
        {
            var current = Current ?? throw new InvalidOperationException("No credentials in storage.");
            if (current.AccessToken != rejectedAccessToken)
            {
                return current;
            }

            await SaveTokensAsync(await requestTokens(current));
            return Current!;
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    // The credentials are replaced, not changed, so a reader never sees a new access token next to an old refresh token.
    private Task SaveTokensAsync(TokenDto tokens)
    {
        var current = Current ?? throw new InvalidOperationException("No credentials in storage.");
        return SaveAsync(new DeviceTokenResponse
        {
            Id = current.Id,
            OrganisationId = current.OrganisationId,
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken
        });
    }
}
