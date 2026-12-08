using Mycelium.Contracts.Dto.Device.Disks;

namespace Mycelium.Worker.Modules.Disks.Api;

/// <summary>The disks endpoint of the device API.</summary>
public interface IDisksApi
{
    Task UpdateDisksAsync(List<DiskDto> disks, CancellationToken cancellationToken);
}
