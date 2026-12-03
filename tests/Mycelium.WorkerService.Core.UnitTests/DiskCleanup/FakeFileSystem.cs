using Mycelium.WorkerService.Core.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.UnitTests.DiskCleanup;

internal sealed class FakeFileSystem : IFileSystem
{
    private readonly Dictionary<string, FileSystemEntry> entries = [];

    public HashSet<string> LockedFiles { get; } = [];
    public HashSet<string> DeniedDirectories { get; } = [];
    public List<string> EnumeratedDirectories { get; } = [];
    public HashSet<string> LinksOnRecheck { get; } = [];

    public void AddDirectory(string path, DateTime lastWriteUtc, bool isLink = false) =>
        entries[path] = new FileSystemEntry(path, true, isLink, 0, lastWriteUtc);

    public void AddFile(string path, long length, DateTime lastWriteUtc) =>
        entries[path] = new FileSystemEntry(path, false, false, length, lastWriteUtc);

    public bool Exists(string path) => entries.ContainsKey(path);

    public bool DirectoryExists(string path) => entries.TryGetValue(path, out var entry) && entry.IsDirectory;

    public bool FileExists(string path) => entries.TryGetValue(path, out var entry) && !entry.IsDirectory;

    public bool IsLink(string path) => LinksOnRecheck.Contains(path) || entries.TryGetValue(path, out var entry) && entry.IsLink;

    public IReadOnlyList<FileSystemEntry> GetEntries(string directory)
    {
        EnumeratedDirectories.Add(directory);
        if (DeniedDirectories.Contains(directory))
        {
            throw new UnauthorizedAccessException($"Access to {directory} denied");
        }

        return entries.Values.Where(e => Parent(e.FullPath) == directory).ToList();
    }

    public void DeleteFile(string path)
    {
        if (LockedFiles.Contains(path))
        {
            throw new IOException($"{path} is in use");
        }

        entries.Remove(path);
    }

    public void DeleteEmptyDirectory(string path)
    {
        if (entries.Values.Any(e => Parent(e.FullPath) == path))
        {
            throw new IOException($"{path} is not empty");
        }

        entries.Remove(path);
    }

    private static string Parent(string path) => path[..path.LastIndexOf('/')];
}
