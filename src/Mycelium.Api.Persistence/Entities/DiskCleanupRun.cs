namespace Mycelium.Api.Persistence.Entities;

public class DiskCleanupRun
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public long BytesFreed { get; private set; }
    public int FilesDeleted { get; private set; }
    public int FilesSkipped { get; private set; }
    public string? Errors { get; private set; }
    public List<DiskCleanupRunTarget> Targets { get; set; } = [];

    public static DiskCleanupRun Record(
        int deviceId,
        DateTime startedAt,
        DateTime completedAt,
        IReadOnlyCollection<DiskCleanupRunTarget> targets,
        IReadOnlyCollection<string> errors) => new()
    {
        DeviceId = deviceId,
        StartedAt = startedAt,
        CompletedAt = completedAt,
        BytesFreed = targets.Sum(target => target.BytesFreed),
        FilesDeleted = targets.Sum(target => target.FilesDeleted),
        FilesSkipped = targets.Sum(target => target.FilesSkipped),
        Errors = errors.Count == 0 ? null : string.Join(Environment.NewLine, errors),
        Targets = [.. targets]
    };
}
