namespace Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;

internal sealed class DirectoryCleanCounters
{
    public long BytesFreed;
    public int FilesDeleted;
    public int FilesSkipped;
    public List<string> Errors { get; } = [];

    public DirectoryCleanResult ToResult() => new(BytesFreed, FilesDeleted, FilesSkipped, Errors);
}
