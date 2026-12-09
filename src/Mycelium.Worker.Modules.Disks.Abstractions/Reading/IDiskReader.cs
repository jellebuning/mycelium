using Mycelium.Contracts.Dto.Device.Disks;

namespace Mycelium.Worker.Modules.Disks.Abstractions.Reading;

/// <summary>Reads the disks of the current OS. One implementation per supported platform.</summary>
public interface IDiskReader
{
    Task<List<DiskDto>> ReadAsync(CancellationToken cancellationToken);
}
