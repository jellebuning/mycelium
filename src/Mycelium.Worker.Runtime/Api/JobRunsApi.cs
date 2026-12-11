using System.Net;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Runtime.Api;

internal sealed class JobRunsApi(HttpClient httpClient, IDeviceIdentity device) : IJobRunsApi
{
    public async Task ReportResultAsync(string key, JobRunReportDto<object> report, CancellationToken cancellationToken)
    {
        await httpClient.PostJsonAsync($"{device.DeviceId}/{key}/result", report, cancellationToken);
    }

    public async Task ReportFailureAsync(string key, JobRunEnvelopeDto envelope, CancellationToken cancellationToken)
    {
        await httpClient.PostJsonAsync($"{device.DeviceId}/jobs/{key}/failure", envelope, cancellationToken);
    }

    public async Task<List<RunJobMessage>> GetPendingAsync(CancellationToken cancellationToken) =>
        await httpClient.GetJsonAsync<List<RunJobMessage>>($"{device.DeviceId}/jobs/pending", cancellationToken) ?? [];

    public async Task<bool> ClaimAsync(string key, int runId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsync($"{device.DeviceId}/jobs/{key}/runs/{runId}/claim", content: null, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
