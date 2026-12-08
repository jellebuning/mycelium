using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Runtime.Api;

internal sealed class ModuleStatusApi(HttpClient httpClient, IDeviceIdentity device) : IModuleStatusApi
{
    public async Task ReportAsync(ModuleStatusDto status, CancellationToken cancellationToken)
    {
        var response = await httpClient.PutAsJsonAsync($"{device.DeviceId}/modules/{status.Key}/status", status, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
