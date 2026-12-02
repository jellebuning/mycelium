namespace Mycelium.WorkerService.Core.DiskCleanup;

public sealed record FileSystemEntry(string FullPath, bool IsDirectory, bool IsLink, long Length, DateTime LastWriteTimeUtc);

public interface IFileSystem
{
    bool DirectoryExists(string path);
    bool FileExists(string path);
    bool IsLink(string path);
    IReadOnlyList<FileSystemEntry> GetEntries(string directory);
    void DeleteFile(string path);
    void DeleteEmptyDirectory(string path);
}
