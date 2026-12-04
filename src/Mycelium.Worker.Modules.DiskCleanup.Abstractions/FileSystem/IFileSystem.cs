namespace Mycelium.Worker.Modules.DiskCleanup.Abstractions.FileSystem;

public interface IFileSystem
{
    bool DirectoryExists(string path);
    bool FileExists(string path);
    bool IsLink(string path);
    IReadOnlyList<FileSystemEntry> GetEntries(string directory);
    void DeleteFile(string path);
    void DeleteEmptyDirectory(string path);
}
