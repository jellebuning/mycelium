using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Software.Api;

internal sealed class SoftwareApi(HttpClient httpClient, IDeviceIdentity device) : ISoftwareApi
{
    public async Task UpdateSoftwareAsync(List<SoftwareDto> software, CancellationToken cancellationToken)
    {
        await httpClient.PutJsonAsync($"{device.DeviceId}/software", software, cancellationToken);
    }
}
