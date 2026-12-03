using Mycelium.Contracts.Dto.Device.Disks;

namespace Mycelium.WorkerService.Core.DeviceInformation.Interfaces;

public interface IDiskInformationRetriever
{
    public List<DiskDto> Retrieve();
}
