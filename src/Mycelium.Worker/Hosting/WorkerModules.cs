using Mycelium.Worker.Modules.DeviceInfo;
using Mycelium.Worker.Modules.DeviceInfo.Windows;
using Mycelium.Worker.Modules.Disk;
using Mycelium.Worker.Modules.Disk.Linux;
using Mycelium.Worker.Modules.Disk.Windows;
using Mycelium.Worker.Modules.DiskCleanup;
using Mycelium.Worker.Modules.DiskCleanup.Linux;
using Mycelium.Worker.Modules.DiskCleanup.Windows;
using Mycelium.Worker.Modules.RemoteAccess;
using Mycelium.Worker.Modules.RemoteAccess.AnyDesk;
using Mycelium.Worker.Modules.Restart;
using Mycelium.Worker.Modules.Restart.Linux;
using Mycelium.Worker.Modules.Restart.Windows;
using Mycelium.Worker.Modules.SecurityInfo;
using Mycelium.Worker.Modules.SecurityInfo.Windows;
using Mycelium.Worker.Modules.SecurityScan;
using Mycelium.Worker.Modules.SecurityScan.Windows;
using Mycelium.Worker.Modules.Software;
using Mycelium.Worker.Modules.Software.Windows;
using Mycelium.Worker.Modules.TimeSync;
using Mycelium.Worker.Modules.TimeSync.Windows;
using Mycelium.Worker.Platform.Windows;

namespace Mycelium.Worker.Hosting;

/// <summary>Registers every module and, per OS, the implementations that exist for it. A module without one is reported as unsupported.</summary>
public static class WorkerModules
{
    public static IServiceCollection AddWorkerModules(this IServiceCollection services)
    {
        services.AddDiskModule()
            .AddDiskCleanupModule()
            .AddDeviceInfoModule()
            .AddSoftwareModule()
            .AddSecurityInfoModule()
            .AddRestartModule()
            .AddTimeSyncModule()
            .AddSecurityScanModule()
            .AddRemoteAccessModule();

        if (OperatingSystem.IsWindows())
        {
            services.AddWindowsImplementations();
        }
        else if (OperatingSystem.IsLinux())
        {
            services.AddLinuxImplementations();
        }

        return services;
    }

    private static void AddWindowsImplementations(this IServiceCollection services) =>
        services.AddWindowsPlatform()
            .AddWindowsDiskReader()
            .AddWindowsDiskCleaner()
            .AddWindowsDeviceInfoReader()
            .AddWindowsSoftwareReader()
            .AddWindowsSecurityInfoReader()
            .AddWindowsDeviceRestarter()
            .AddWindowsTimeSynchronizer()
            .AddWindowsSecurityScanner()
            .AddAnyDeskRemoteAccess();

    private static void AddLinuxImplementations(this IServiceCollection services) =>
        services.AddLinuxDiskReader()
            .AddLinuxDiskCleaner()
            .AddLinuxDeviceRestarter();
}
