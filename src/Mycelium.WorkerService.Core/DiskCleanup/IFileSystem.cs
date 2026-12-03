using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.DiskCleanup;

public interface IFileSystem
{
    bool DirectoryExists(string path);
    bool FileExists(string path);
    bool IsLink(string path);
    IReadOnlyList<FileSystemEntry> GetEntries(string directory);
    void DeleteFile(string path);
    void DeleteEmptyDirectory(string path);
}
