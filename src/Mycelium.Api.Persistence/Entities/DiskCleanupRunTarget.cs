namespace Mycelium.Api.Persistence.Entities;

public class DiskCleanupRunTarget
{
    public int Id { get; set; }
    public int DiskCleanupRunId { get; set; }
    public required string Target { get; set; }
    public long BytesFreed { get; set; }
    public int FilesDeleted { get; set; }
    public int FilesSkipped { get; set; }
    public List<string> Errors { get; set; } = [];
}
