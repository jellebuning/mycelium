namespace Mycelium.WorkerService.Core.DiskCleanup.Models;

public sealed record DirectoryCleanResult(long BytesFreed, int FilesDeleted, int FilesSkipped, List<string> Errors);
