namespace Mycelium.Worker.Modules.DiskCleanup.Abstractions.FileSystem;

public sealed record FileSystemEntry(string FullPath, bool IsDirectory, bool IsLink, long Length, DateTime LastWriteTimeUtc);
