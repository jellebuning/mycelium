namespace Mycelium.Contracts.Dto.Device.Security;

public class SecurityDto
{
    public required LastSecurityScanDto LastSecurityScanDto { get; set; }
    public bool AntivirusEnabled { get; set; }
    public DateTime? LastAntivirusUpdate { get; set; }
    public DateTime? LastAntispywareUpdate { get; set; }
    public bool RealTimeProtectionEnabled { get;set; }
    public bool NisEnabled { get; set; }   
    public bool TamperProtectionEnabled { get; set; }
    public bool AntispywareEnabled { get; set; }
    public bool IsVirtualMachine { get; set; }
    
    public FirewallSettingsDto FirewallSettingsDto { get; set; } = null!;
}
