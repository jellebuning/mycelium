namespace Mycelium.Api.Persistence.Entities;

public class DiskCleanupRun : IJobRun
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public JobRunStatus Status { get; set; }
    public string? Error { get; set; }
    public List<DiskCleanupRunTarget> Targets { get; set; } = [];

    public long BytesFreed => Targets.Sum(target => target.BytesFreed);
    public int FilesDeleted => Targets.Sum(target => target.FilesDeleted);
    public int FilesSkipped => Targets.Sum(target => target.FilesSkipped);
}
