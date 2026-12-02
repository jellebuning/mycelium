using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.WorkerService.Common.Helpers;
using Mycelium.WorkerService.Core.DiskCleanup;

namespace Mycelium.WorkerService.Core.Linux.DiskCleanup;

public sealed class LinuxDiskCleaner(IFileSystem fileSystem, IProcessRunner processRunner) : IDiskCleaner
{
    private static readonly string[] TemporaryDirectories = ["/tmp", "/var/tmp"];
    private const string JournalDirectory = "/var/log/journal";

    public async Task<DiskCleanupReport> Clean(DiskCleanupMessage message, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var targets = new List<DiskCleanupTargetDto>();
        var cleaner = new DirectoryCleaner(fileSystem);
        var now = DateTime.UtcNow;

        foreach (var root in TemporaryDirectories)
        {
            var result = cleaner.Clean(root, message.MinimumAge, now, cancellationToken);
            targets.Add(new DiskCleanupTargetDto(root, result.BytesFreed, result.FilesDeleted, result.FilesSkipped));
            errors.AddRange(result.Errors);
        }

        if (fileSystem.FileExists("/usr/bin/apt-get"))
        {
            targets.Add(await RunCommand("apt clean", "/var/cache/apt/archives", "/usr/bin/apt-get", "clean", cleaner, errors, cancellationToken));
        }
        else if (fileSystem.FileExists("/usr/bin/dnf"))
        {
            targets.Add(await RunCommand("dnf clean all", "/var/cache/dnf", "/usr/bin/dnf", "clean all", cleaner, errors, cancellationToken));
        }

        if (fileSystem.FileExists("/usr/bin/journalctl"))
        {
            var seconds = (long)Math.Max(1, message.JournalRetention.TotalSeconds);
            targets.Add(await RunCommand("journalctl vacuum", JournalDirectory, "/usr/bin/journalctl", $"--vacuum-time={seconds}s", cleaner, errors, cancellationToken));
        }

        return new DiskCleanupReport(targets, errors);
    }

    private async Task<DiskCleanupTargetDto> RunCommand(
        string name,
        string measuredDirectory,
        string fileName,
        string arguments,
        DirectoryCleaner cleaner,
        List<string> errors,
        CancellationToken cancellationToken)
    {
        var before = cleaner.Measure(measuredDirectory, cancellationToken);

        try
        {
            using var process = processRunner.Start(fileName, arguments);
            process.ReadToEnd();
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
        return new DiskCleanupTargetDto(name, Math.Max(0, before - after), 0, 0);
    }
}
