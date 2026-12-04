namespace Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;

public sealed record DirectoryCleanResult(long BytesFreed, int FilesDeleted, int FilesSkipped, List<string> Errors);
