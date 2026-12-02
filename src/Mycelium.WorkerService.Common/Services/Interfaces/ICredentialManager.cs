using Mycelium.Contracts.DTO.Auth;
using Mycelium.Contracts.DTO.Device.Registration;

namespace Mycelium.WorkerService.Common.Services.Interfaces;

public interface ICredentialManager
{
    public Task SetDeviceDetailsAsync(DeviceTokenResponse deviceTokenResponse);
    public Task SetTokensAsync(TokenDto tokens);
    public Task<DeviceTokenResponse?> GetDeviceDetailsAsync();
}