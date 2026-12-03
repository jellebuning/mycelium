namespace Mycelium.Contracts.Dto.Device.Security;

public class LastSecurityScanDto
{
    public DateTime? LastScan { get; set; }
    public TimeSpan? Duration { get; set; }
}
