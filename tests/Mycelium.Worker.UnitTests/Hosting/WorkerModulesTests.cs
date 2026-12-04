using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Hosting;
using NSubstitute;

namespace Mycelium.Worker.UnitTests.Hosting;

public class WorkerModulesTests
{
    private static readonly string[] AllKeys = ["device-info", "disk", "disk-cleanup", "remote-access", "restart", "security-info", "security-scan", "software", "time-sync"];
    private static readonly string[] LinuxKeys = ["disk", "disk-cleanup", "restart"];

    private static ServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Substitute.For<IProcessRunner>());
        services.AddSingleton(Substitute.For<IDeviceApiClient>());
        services.AddSingleton(TimeProvider.System);
        services.AddWorkerModules();

        // Validating on build proves the composition has no missing registrations on this OS.
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    [Test]
    public void TheCompositionBuildsWithoutErrors_AndRegistersOnlyTheModulesThisOsSupports()
    {
        using var provider = Build();

        var keys = provider.GetServices<IWorkerModule>().Select(m => m.Key).Order().ToList();

        if (OperatingSystem.IsWindows())
        {
            Assert.That(keys, Is.EqualTo(AllKeys));
        }
        else if (OperatingSystem.IsLinux())
        {
            Assert.That(keys, Is.EqualTo(LinuxKeys));
        }
        else
        {
            Assert.That(keys, Is.Empty);
        }
    }
}
