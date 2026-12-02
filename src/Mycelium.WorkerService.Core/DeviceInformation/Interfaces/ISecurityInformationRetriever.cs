using Mycelium.Contracts.DTO.Device.Security;

namespace Mycelium.WorkerService.Core.DeviceInformation.Interfaces;

public interface ISecurityInformationRetriever
{
    public SecurityDto Retrieve();
}