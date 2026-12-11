using Mycelium.Worker.Modules.Access.AnyDesk;
using Mycelium.Worker.Modules.Disks.Linux;
using Mycelium.Worker.Modules.Disks.Windows;
using Mycelium.Worker.Modules.Machine.Linux;
using Mycelium.Worker.Modules.Machine.Windows;
using Mycelium.Worker.Modules.Security.Windows;
using Mycelium.Worker.Modules.Software.Windows;
using Mycelium.Worker.Platform.Windows;

namespace Mycelium.Worker.Hosting;

/// <summary>Registers, per OS, the modules that have an implementation for it. A module that is not registered does not run.</summary>
public static class WorkerModules
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWorkerModules()
        {
            if (OperatingSystem.IsWindows())
            {
                services.AddWindowsPlatform()
                    .AddWindowsDisks()
                    .AddWindowsSecurity()
                    .AddWindowsSoftware()
                    .AddWindowsMachine()
                    .AddAnyDeskAccess();
            }
            else if (OperatingSystem.IsLinux())
            {
                services.AddLinuxDisks()
                    .AddLinuxMachine();
            }

            return services;
        }
    }
}
