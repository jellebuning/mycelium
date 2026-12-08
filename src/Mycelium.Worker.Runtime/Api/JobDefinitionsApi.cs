using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Runtime.Api;

internal sealed class JobDefinitionsApi(HttpClient httpClient, IDeviceIdentity device) : IJobDefinitionsApi
{
    public async Task<IReadOnlyList<JobDefinitionDto>> GetDefinitionsAsync(CancellationToken cancellationToken) =>
        await httpClient.GetFromJsonAsync<List<JobDefinitionDto>>($"{device.DeviceId}/jobs", WorkerJson.Options, cancellationToken) ?? [];
}
