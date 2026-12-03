using Mycelium.Contracts.Dto.Device.Software;

namespace Mycelium.WorkerService.Core.DeviceInformation.Interfaces;

public interface ISoftwareInformationRetriever
{
    public List<SoftwareDto> Retrieve();
}