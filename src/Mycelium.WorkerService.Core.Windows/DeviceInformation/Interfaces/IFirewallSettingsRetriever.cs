using Mycelium.Contracts.DTO.Device.Security;

namespace Mycelium.WorkerService.Core.Windows.DeviceInformation.Interfaces;

public interface IFirewallSettingsRetriever
{
    public FirewallSettingsDto Retrieve();
}