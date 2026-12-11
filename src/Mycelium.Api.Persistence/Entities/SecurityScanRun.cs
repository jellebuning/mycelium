namespace Mycelium.Api.Persistence.Entities;

public class SecurityScanRun : IJobRun
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public JobRunStatus Status { get; set; }
    public string? Error { get; set; }
}
