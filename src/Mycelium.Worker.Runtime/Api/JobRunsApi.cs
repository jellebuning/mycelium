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
}
