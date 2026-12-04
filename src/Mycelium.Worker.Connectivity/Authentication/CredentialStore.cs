using System.Text.Json;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Worker.Connectivity.Configuration;

namespace Mycelium.Worker.Connectivity.Authentication;

/// <summary>Holds the device credentials in memory and in credentials.json. Ported unchanged: plaintext at rest.</summary>
internal sealed class CredentialStore(ConnectivityOptions options)
{
    private readonly SemaphoreSlim _gate = new(1, 1);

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

    public Task SaveTokensAsync(TokenDto tokens)
    {
        var current = Current ?? throw new InvalidOperationException("No credentials in storage.");
        current.AccessToken = tokens.AccessToken;
        current.RefreshToken = tokens.RefreshToken;
        return SaveAsync(current);
    }
}
