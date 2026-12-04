using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.Cleaning;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.FileSystem;
using Mycelium.Worker.Modules.DiskCleanup.Windows.Cleaning;

namespace Mycelium.Worker.Modules.DiskCleanup.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDiskCleaner(this IServiceCollection services)
    {
        services.TryAddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<IDiskCleaner>(provider => new WindowsDiskCleaner(
            provider.GetRequiredService<IFileSystem>(),
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) ?? string.Empty));
        return services;
    }
}
