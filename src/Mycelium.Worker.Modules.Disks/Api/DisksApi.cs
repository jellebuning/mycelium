using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Disks.Api;

internal sealed class DisksApi(HttpClient httpClient, IDeviceIdentity device) : IDisksApi
{
    public async Task UpdateDisksAsync(List<DiskDto> disks, CancellationToken cancellationToken)
    {
        await httpClient.PutJsonAsync($"{device.DeviceId}/disks", disks, cancellationToken);
    }
}
