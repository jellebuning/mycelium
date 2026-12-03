namespace Mycelium.Contracts.Dto.Device.Security;

public class FirewallSettingsDto
{
    public bool DomainFirewallEnabled { get; set; }
    public bool PrivateFirewallEnabled { get; set; }
    public bool PublicFirewallEnabled { get; set; }
}
