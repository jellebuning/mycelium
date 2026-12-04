using Mycelium.Contracts.Dto.Device.Security;

namespace Mycelium.Worker.Modules.SecurityInfo.Windows.Reading;

public interface IFirewallSettingsReader
{
    FirewallSettingsDto Read();
}
