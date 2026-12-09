using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Abstractions.Reading;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;
using Mycelium.Worker.Modules.Machine.Collectors;
using Mycelium.Worker.Modules.Machine.Jobs;
using Mycelium.Worker.Modules.Machine.Restarting;
using Mycelium.Worker.Modules.Machine.Windows.Hardware;
using Mycelium.Worker.Modules.Machine.Windows.Reading;
using Mycelium.Worker.Modules.Machine.Windows.Synchronizing;

namespace Mycelium.Worker.Modules.Machine.Windows;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWindowsMachine()
        {
            services.AddMachineApi();
            services.AddSingleton<IWorkerModule, DeviceInfoCollector>();
            services.AddSingleton<IMemoryInfoProvider, MemoryInfoProvider>();
            services.AddSingleton<IDeviceInfoReader, WindowsDeviceInfoReader>();
            services.AddSingleton<IWorkerModule, RestartJob>();
            services.AddSingleton<IDeviceRestarter>(provider 
                => new ProcessDeviceRestarter(provider.GetRequiredService<IProcessRunner>(), "shutdown.exe", "/r /t 10 /c \"Restart requested from Mycelium\""));
            services.AddSingleton<IWorkerModule, TimeSyncJob>();
            services.AddSingleton<ITimeSynchronizer, WindowsTimeSynchronizer>();
            return services;
        }
    }
}
