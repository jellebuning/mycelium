using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.FileSystem;
using Mycelium.Worker.Modules.DiskCleanup.Linux.Cleaning;

namespace Mycelium.Worker.Modules.DiskCleanup.Linux;

public static class DependencyInjection
{
    /// <summary>Needs an <c>IProcessRunner</c> registered by the host.</summary>
    public static IServiceCollection AddLinuxDiskCleaner(this IServiceCollection services)
    {
        services.TryAddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<IDiskCleaner, LinuxDiskCleaner>();
        return services;
    }
}
