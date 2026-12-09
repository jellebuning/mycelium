using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Abstractions.FileSystem;

namespace Mycelium.Worker.Modules.Disks.Windows.Cleaning;

public sealed class WindowsDiskCleaner(IFileSystem fileSystem, string windowsDirectory, string usersDirectory, TimeProvider timeProvider) : IDiskCleaner
{
    public Task<DiskCleanupResultDto> Clean(DiskCleanupOptions options, CancellationToken cancellationToken)
    {
        var targets = new List<DiskCleanupTargetDto>();
        var cleaner = new DirectoryCleaner(fileSystem);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var root in GetTargets(targets))
        {
            var result = cleaner.Clean(root, options.MinimumAge, now, cancellationToken);
            targets.Add(new DiskCleanupTargetDto(root, result.BytesFreed, result.FilesDeleted, result.FilesSkipped, result.Errors));
        }

        return Task.FromResult(new DiskCleanupResultDto(targets));
    }

    private List<string> GetTargets(List<DiskCleanupTargetDto> failed)
    {
        var targets = new List<string> { Path.Combine(windowsDirectory, "Temp") };

        try
        {
            targets.AddRange(fileSystem.GetEntries(usersDirectory)
                .Where(entry => entry is { IsDirectory: true, IsLink: false })
                .Where(entry => !HasLinkedAncestor(entry.FullPath))
                .Select(entry => Path.Combine(entry.FullPath, "AppData", "Local", "Temp")));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            failed.Add(new DiskCleanupTargetDto(usersDirectory, 0, 0, 0, [ex.Message]));
        }

        return targets;
    }

    private bool HasLinkedAncestor(string profileDirectory)
    {
        var appData = Path.Combine(profileDirectory, "AppData");
        var local = Path.Combine(appData, "Local");
        return IsExistingLink(appData) || IsExistingLink(local);
    }

    private bool IsExistingLink(string path) => fileSystem.DirectoryExists(path) && fileSystem.IsLink(path);
}
