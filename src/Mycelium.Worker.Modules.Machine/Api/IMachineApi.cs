using Mycelium.Contracts.Dto.Device.Information;

namespace Mycelium.Worker.Modules.Machine.Api;

/// <summary>The machine endpoint of the device API.</summary>
public interface IMachineApi
{
    Task UpdateInformationAsync(InformationDto information, CancellationToken cancellationToken);
}
