using Mycelium.Contracts.Dto.Device.Security;

namespace Mycelium.Worker.Modules.Security.Windows.Reading;

public interface IFirewallSettingsReader
{
    FirewallSettingsDto Read();
}
