using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Disks.Api;

internal sealed class DisksApi(HttpClient httpClient, IDeviceIdentity device) : IDisksApi
{
    public async Task UpdateDisksAsync(List<DiskDto> disks, CancellationToken cancellationToken)
    {
        var response = await httpClient.PutAsJsonAsync($"{device.DeviceId}/disks", disks, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
