using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Security.Api;

internal sealed class SecurityApi(HttpClient httpClient, IDeviceIdentity device) : ISecurityApi
{
    public async Task UpdateSecurityAsync(SecurityDto security, CancellationToken cancellationToken)
    {
        await httpClient.PutJsonAsync($"{device.DeviceId}/security", security, cancellationToken);
    }
}
