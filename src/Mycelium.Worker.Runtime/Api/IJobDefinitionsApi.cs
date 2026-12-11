using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Worker.Runtime.Api;

/// <summary>The job definitions of this device: what runs, when and with which timeout.</summary>
public interface IJobDefinitionsApi
{
    Task<IReadOnlyList<JobDefinitionDto>> GetDefinitionsAsync(CancellationToken cancellationToken);
}
