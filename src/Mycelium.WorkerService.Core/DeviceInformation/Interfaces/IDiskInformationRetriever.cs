using Mycelium.Contracts.DTO.Device.Disks;

namespace Mycelium.WorkerService.Core.DeviceInformation.Interfaces;

public interface IDiskInformationRetriever
{
    public List<DiskDto> Retrieve();
}
