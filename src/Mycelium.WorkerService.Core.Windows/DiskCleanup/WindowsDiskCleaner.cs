using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup;
using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.Windows.DiskCleanup;

public sealed class WindowsDiskCleaner(IFileSystem fileSystem, string windowsDirectory, string usersDirectory) : IDiskCleaner
{
    public Task<DiskCleanupReport> Clean(DiskCleanupMessage message, CancellationToken cancellationToken)
    {
        var targets = new List<DiskCleanupTargetDto>();
        var cleaner = new DirectoryCleaner(fileSystem);
        var now = DateTime.UtcNow;

        foreach (var root in GetTargets(targets))
        {
            var result = cleaner.Clean(root, message.MinimumAge, now, cancellationToken);
            targets.Add(new DiskCleanupTargetDto(root, result.BytesFreed, result.FilesDeleted, result.FilesSkipped, result.Errors));
        }

        return Task.FromResult(new DiskCleanupReport(targets));
    }

    private List<string> GetTargets(List<DiskCleanupTargetDto> failed)
    {
        var targets = new List<string> { Path.Combine(windowsDirectory, "Temp") };

        try
        {
            targets.AddRange(fileSystem.GetEntries(usersDirectory)
                .Where(entry => entry.IsDirectory && !entry.IsLink)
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
