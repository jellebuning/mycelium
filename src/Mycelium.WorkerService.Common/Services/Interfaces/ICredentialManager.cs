using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Dto.Device.Registration;

namespace Mycelium.WorkerService.Common.Services.Interfaces;

public interface ICredentialManager
{
    public Task SetDeviceDetailsAsync(DeviceTokenResponse deviceTokenResponse);
    public Task SetTokensAsync(TokenDto tokens);
    public Task<DeviceTokenResponse?> GetDeviceDetailsAsync();
}