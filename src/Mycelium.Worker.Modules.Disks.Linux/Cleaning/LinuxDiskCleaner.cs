using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Abstractions.FileSystem;

namespace Mycelium.Worker.Modules.Disks.Linux.Cleaning;

public sealed class LinuxDiskCleaner(IFileSystem fileSystem, IProcessRunner processRunner, TimeProvider timeProvider) : IDiskCleaner
{
    private static readonly string[] TemporaryDirectories = ["/tmp", "/var/tmp"];
    private static readonly string[] ProtectedSuffixes = [".sock", ".socket", ".pid", ".lock"];
    private const string JournalDirectory = "/var/log/journal";

    public async Task<DiskCleanupResultDto> Clean(DiskCleanupOptions options, CancellationToken cancellationToken)
    {
        var targets = new List<DiskCleanupTargetDto>();
        var cleaner = new DirectoryCleaner(fileSystem, IsProtected);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var root in TemporaryDirectories)
        {
            var result = cleaner.Clean(root, options.MinimumAge, now, cancellationToken);
            targets.Add(new DiskCleanupTargetDto(root, result.BytesFreed, result.FilesDeleted, result.FilesSkipped, result.Errors));
        }

        if (fileSystem.FileExists("/usr/bin/apt-get"))
        {
            targets.Add(await RunCommand("apt clean", "/var/cache/apt/archives", "/usr/bin/apt-get", "clean", cleaner, cancellationToken));
        }
        else if (fileSystem.FileExists("/usr/bin/dnf"))
        {
            targets.Add(await RunCommand("dnf clean all", "/var/cache/dnf", "/usr/bin/dnf", "clean all", cleaner, cancellationToken));
        }

        if (fileSystem.FileExists("/usr/bin/journalctl"))
        {
            var seconds = (long)Math.Max(1, options.JournalRetention.TotalSeconds);
            targets.Add(await RunCommand("journalctl vacuum", JournalDirectory, "/usr/bin/journalctl", $"--vacuum-time={seconds}s", cleaner, cancellationToken));
        }

        return new DiskCleanupResultDto(targets);
    }

    private static bool IsProtected(FileSystemEntry entry)
    {
        var name = Path.GetFileName(entry.FullPath);
        return name.StartsWith('.')
            || name.StartsWith("systemd-private-", StringComparison.Ordinal)
            || ProtectedSuffixes.Any(suffix => name.EndsWith(suffix, StringComparison.Ordinal));
    }

    private async Task<DiskCleanupTargetDto> RunCommand(
        string name,
        string measuredDirectory,
        string fileName,
        string arguments,
        DirectoryCleaner cleaner,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var before = cleaner.Measure(measuredDirectory, cancellationToken);

        try
        {
            using var process = processRunner.Start(fileName, arguments);
            await process.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            if (process.ExitCode != 0)
            {
                errors.Add($"{name}: exited with code {process.ExitCode}");
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errors.Add($"{name}: {ex.Message}");
        }

        var after = cleaner.Measure(measuredDirectory, cancellationToken);
        return new DiskCleanupTargetDto(name, Math.Max(0, before - after), 0, 0, errors);
    }
}
