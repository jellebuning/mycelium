using Mycelium.Contracts.Dto.Device.Information;

namespace Mycelium.WorkerService.Core.DeviceInformation.Interfaces;

public interface IDeviceInformationRetriever
{
    public InformationDto Retrieve();
}