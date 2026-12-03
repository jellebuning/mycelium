using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.DiskCleanup;

public sealed class PhysicalFileSystem : IFileSystem
{
    public bool DirectoryExists(string path) => Directory.Exists(path);

    public bool FileExists(string path) => File.Exists(path);

    public bool IsLink(string path)
    {
        var info = new DirectoryInfo(path);
        return info.Exists && IsLink(info);
    }

    public IReadOnlyList<FileSystemEntry> GetEntries(string directory)
    {
        var entries = new List<FileSystemEntry>();
        foreach (var info in new DirectoryInfo(directory).EnumerateFileSystemInfos())
        {
            try
            {
                var isLink = IsLink(info);
                var length = info is FileInfo file && !isLink ? file.Length : 0;
                entries.Add(new FileSystemEntry(info.FullName, info is DirectoryInfo, isLink, length, info.LastWriteTimeUtc));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }

        return entries;
    }

    public void DeleteFile(string path) => File.Delete(path);

    public void DeleteEmptyDirectory(string path) => Directory.Delete(path, false);

    private static bool IsLink(FileSystemInfo info) =>
        info.Attributes.HasFlag(FileAttributes.ReparsePoint) || info.LinkTarget is not null;
}
