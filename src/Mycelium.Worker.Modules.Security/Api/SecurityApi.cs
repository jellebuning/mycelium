using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Security.Api;

internal sealed class SecurityApi(HttpClient httpClient, IDeviceIdentity device) : ISecurityApi
{
    public async Task UpdateSecurityAsync(SecurityDto security, CancellationToken cancellationToken)
    {
        var response = await httpClient.PutAsJsonAsync($"{device.DeviceId}/security", security, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
