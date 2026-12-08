using Mycelium.Contracts.Dto.Device.Software;

namespace Mycelium.Worker.Modules.Software.Api;

/// <summary>The software endpoint of the device API.</summary>
public interface ISoftwareApi
{
    Task UpdateSoftwareAsync(List<SoftwareDto> software, CancellationToken cancellationToken);
}
