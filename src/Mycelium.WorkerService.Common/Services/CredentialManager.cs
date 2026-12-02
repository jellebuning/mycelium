using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Mycelium.Contracts.DTO.Auth;
using Mycelium.Contracts.DTO.Device.Registration;
using Mycelium.WorkerService.Common.Services.Interfaces;

namespace Mycelium.WorkerService.Common.Services;

public class CredentialManager(IConfiguration configuration) : ICredentialManager
{
    private static readonly string Path =
        System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "credentials.json");

    public async Task SetDeviceDetailsAsync(DeviceTokenResponse deviceTokenResponse)
    {
        configuration["Id"] = deviceTokenResponse.Id.ToString();
        configuration["OrganisationId"] = deviceTokenResponse.OrganisationId.ToString();
        configuration["AccessToken"] = deviceTokenResponse.AccessToken;
        configuration["RefreshToken"] = deviceTokenResponse.RefreshToken;
        await File.WriteAllTextAsync(Path, JsonSerializer.Serialize(deviceTokenResponse));
    }

    public async Task SetTokensAsync(TokenDto tokens)
    {
        var deviceModel = await GetDeviceDetailsAsync() ?? throw new Exception("No model in storage");
        deviceModel.AccessToken = tokens.AccessToken;
        deviceModel.RefreshToken = tokens.RefreshToken;
        await SetDeviceDetailsAsync(deviceModel);
    }

    public async Task<DeviceTokenResponse?> GetDeviceDetailsAsync()
    {
        if (!File.Exists(Path))
        {
            return null;
        }

        var fileContent = await File.ReadAllTextAsync(Path);
        return JsonSerializer.Deserialize<DeviceTokenResponse>(fileContent);
    }
}