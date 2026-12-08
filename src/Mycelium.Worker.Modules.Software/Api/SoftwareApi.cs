using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Software.Api;

internal sealed class SoftwareApi(HttpClient httpClient, IDeviceIdentity device) : ISoftwareApi
{
    public async Task UpdateSoftwareAsync(List<SoftwareDto> software, CancellationToken cancellationToken)
    {
        var response = await httpClient.PutAsJsonAsync($"{device.DeviceId}/software", software, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
