namespace Mycelium.Worker.Modules.Disks.Abstractions.FileSystem;

public sealed record FileSystemEntry(string FullPath, bool IsDirectory, bool IsLink, long Length, DateTime LastWriteTimeUtc);
