using Mycelium.Contracts.Dto.Device.Disks;

namespace Mycelium.Worker.Modules.Disk.Abstractions.Reading;

/// <summary>Reads the disks of the current OS. One implementation per supported platform.</summary>
public interface IDiskReader
{
    List<DiskDto> Read();
}
