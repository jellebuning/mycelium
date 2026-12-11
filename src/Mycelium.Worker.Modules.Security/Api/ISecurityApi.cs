using Mycelium.Contracts.Dto.Device.Security;

namespace Mycelium.Worker.Modules.Security.Api;

/// <summary>The security endpoint of the device API.</summary>
public interface ISecurityApi
{
    Task UpdateSecurityAsync(SecurityDto security, CancellationToken cancellationToken);
}
