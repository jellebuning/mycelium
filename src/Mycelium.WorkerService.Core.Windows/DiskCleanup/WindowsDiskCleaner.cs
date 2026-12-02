using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.WorkerService.Core.DiskCleanup;

namespace Mycelium.WorkerService.Core.Windows.DiskCleanup;

public sealed class WindowsDiskCleaner(IFileSystem fileSystem, string windowsDirectory, string usersDirectory) : IDiskCleaner
{
    public Task<DiskCleanupReport> Clean(DiskCleanupMessage message, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var targets = new List<DiskCleanupTargetDto>();
        var cleaner = new DirectoryCleaner(fileSystem);
        var now = DateTime.UtcNow;

        foreach (var root in GetTargets(errors))
        {
            var result = cleaner.Clean(root, message.MinimumAge, now, cancellationToken);
            targets.Add(new DiskCleanupTargetDto(root, result.BytesFreed, result.FilesDeleted, result.FilesSkipped));
            errors.AddRange(result.Errors);
        }

        return Task.FromResult(new DiskCleanupReport(targets, errors));
    }

    private List<string> GetTargets(List<string> errors)
    {
        var targets = new List<string> { Path.Combine(windowsDirectory, "Temp") };

        try
        {
            targets.AddRange(fileSystem.GetEntries(usersDirectory)
                .Where(entry => entry.IsDirectory && !entry.IsLink)
                .Select(entry => Path.Combine(entry.FullPath, "AppData", "Local", "Temp")));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            errors.Add($"{usersDirectory}: {ex.Message}");
        }

        return targets;
    }
}
