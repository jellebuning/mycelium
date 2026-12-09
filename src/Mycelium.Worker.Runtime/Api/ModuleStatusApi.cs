using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Runtime.Api;

internal sealed class ModuleStatusApi(HttpClient httpClient, IDeviceIdentity device) : IModuleStatusApi
{
    public async Task ReportAsync(ModuleStatusDto status, CancellationToken cancellationToken)
    {
        await httpClient.PutJsonAsync($"{device.DeviceId}/modules/{status.Key}/status", status, cancellationToken);
    }
}
