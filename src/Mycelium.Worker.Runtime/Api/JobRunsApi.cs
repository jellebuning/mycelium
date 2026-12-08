using System.Net.Http.Json;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Runtime.Api;

internal sealed class JobRunsApi(HttpClient httpClient, IDeviceIdentity device) : IJobRunsApi
{
    public async Task ReportResultAsync(string key, JobRunReportDto<object> report, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync($"{device.DeviceId}/{key}/result", report, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task ReportFailureAsync(string key, JobRunEnvelopeDto envelope, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync($"{device.DeviceId}/jobs/{key}/failure", envelope, WorkerJson.Options, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
