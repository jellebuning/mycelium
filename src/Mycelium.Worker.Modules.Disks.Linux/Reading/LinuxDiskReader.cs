using System.Text.Json;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Disks.Linux.Reading;

public sealed class LinuxDiskReader(IProcessRunner processRunner) : IDiskReader
{
    public async Task<List<DiskDto>> ReadAsync(CancellationToken cancellationToken)
    {
        var mountLines = TryReadMountLines();
        var healthByParentDisk = new Dictionary<string, string?>();
        var disks = new List<DiskDto>();

        foreach (var drive in DriveInfo.GetDrives().Where(drive => drive.IsReady))
        {
            var device = mountLines is null ? null : FindDeviceForMountPoint(mountLines, drive.Name);
            if (mountLines is not null && !IsBlockDevice(device))
            {
                continue;
            }

            disks.Add(new DiskDto
            {
                Name = drive.Name,
                Size = drive.TotalSize,
                Used = drive.TotalSize - drive.TotalFreeSpace,
                IsOsDisk = drive.Name == "/",
                HealthStatus = device is null ? null : await TryGetHealthStatusAsync(device, healthByParentDisk, cancellationToken)
            });
        }

        return disks;
    }

    internal static bool IsBlockDevice(string? device)
    {
        return device is not null
               && device.StartsWith("/dev/", StringComparison.Ordinal)
               && !device.StartsWith("/dev/loop", StringComparison.Ordinal);
    }

    private static List<string>? TryReadMountLines()
    {
        try
        {
            return File.ReadLines("/proc/mounts").ToList();
        }
        catch
        {
            return null;
        }
    }

    private async Task<string?> TryGetHealthStatusAsync(string device, Dictionary<string, string?> healthByParentDisk, CancellationToken cancellationToken)
    {
        try
        {
            return await GetHealthForDeviceAsync(device, healthByParentDisk, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }

    internal Task<string?> GetHealthForDeviceAsync(string device, CancellationToken cancellationToken)
    {
        return GetHealthForDeviceAsync(device, new Dictionary<string, string?>(), cancellationToken);
    }

    internal async Task<string?> GetHealthForDeviceAsync(string device, Dictionary<string, string?> healthByParentDisk, CancellationToken cancellationToken)
    {
        var parentDisk = await GetParentDiskAsync(device, cancellationToken);
        if (healthByParentDisk.TryGetValue(parentDisk, out var cachedHealth))
        {
            return cachedHealth;
        }

        var health = ParseSmartctlHealth(await RunProcessAsync("smartctl", $"-a -j {parentDisk}", cancellationToken));
        healthByParentDisk[parentDisk] = health;
        return health;
    }

    internal static string? ParseSmartctlHealth(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.TryGetProperty("smart_status", out var smartStatus) &&
            smartStatus.TryGetProperty("passed", out var passed))
        {
            return passed.GetBoolean() ? DiskHealthStatus.Ok : DiskHealthStatus.Failing;
        }

        return null;
    }

    internal static string? FindDeviceForMountPoint(IEnumerable<string> mountLines, string mountPoint)
    {
        foreach (var line in mountLines)
        {
            var parts = line.Split(' ');
            if (parts.Length >= 2 && parts[1].Replace(@"\040", " ") == mountPoint)
            {
                return parts[0];
            }
        }

        return null;
    }

    internal async Task<string> GetParentDiskAsync(string device, CancellationToken cancellationToken)
    {
        var parentName = (await RunProcessAsync("lsblk", $"-no pkname {device}", cancellationToken)).Trim();
        return string.IsNullOrEmpty(parentName) ? device : $"/dev/{parentName}";
    }

    private async Task<string> RunProcessAsync(string fileName, string arguments, CancellationToken cancellationToken)
    {
        using var handle = processRunner.Start(fileName, arguments);
        var output = await handle.ReadToEndAsync(cancellationToken);
        await handle.WaitForExitAsync(cancellationToken);
        return output;
    }
}
