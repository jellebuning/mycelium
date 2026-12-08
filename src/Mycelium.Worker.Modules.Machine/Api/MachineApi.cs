using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Modules.Machine.Api;

internal sealed class MachineApi(HttpClient httpClient, IDeviceIdentity device) : IMachineApi
{
    public async Task UpdateInformationAsync(InformationDto information, CancellationToken cancellationToken)
    {
        var response = await httpClient.PutAsJsonAsync(device.DeviceId.ToString(), information, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
