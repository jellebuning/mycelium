namespace Mycelium.WorkerService.Core.DiskCleanup.Models;

public sealed record FileSystemEntry(string FullPath, bool IsDirectory, bool IsLink, long Length, DateTime LastWriteTimeUtc);
