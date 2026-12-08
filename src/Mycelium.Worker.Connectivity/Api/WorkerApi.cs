using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Runtime.Api;

namespace Mycelium.Worker.Connectivity.Api;

/// <summary>The runtime's own endpoints: job definitions, module status and failed runs.</summary>
internal sealed class WorkerApi(IDeviceApiClient api) : IWorkerApi
{
    public async Task<IReadOnlyList<JobDefinitionDto>> GetDefinitionsAsync(CancellationToken cancellationToken) =>
        await api.GetAsync<List<JobDefinitionDto>>("jobs", cancellationToken) ?? [];

    public Task ReportModuleStatusAsync(ModuleStatusDto status, CancellationToken cancellationToken) =>
        api.PutAsync($"modules/{status.Key}/status", status, cancellationToken);

    public Task ReportRunResultAsync(string key, JobRunReportDto<object> report, CancellationToken cancellationToken) =>
        api.PostAsync($"{key}/result", report, cancellationToken);

    public Task ReportRunFailureAsync(string key, JobRunEnvelopeDto envelope, CancellationToken cancellationToken) =>
        api.PostAsync($"jobs/{key}/failure", envelope, cancellationToken);
}
