using Mycelium.Contracts.DTO.Device.Registration;

namespace Mycelium.WorkerService.Common.Api.Interfaces;

public interface IAuthenticationHandler
{
    public Task<DeviceTokenResponse> EnsureAuthenticatedAsync(Guid organisationHash, string name, CancellationToken cancellationToken);
}