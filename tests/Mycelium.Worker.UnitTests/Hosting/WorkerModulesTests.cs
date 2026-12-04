using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Hosting;
using NSubstitute;

namespace Mycelium.Worker.UnitTests.Hosting;

public class WorkerModulesTests
{
    private static readonly string[] CollectorKeys = ["device-info", "disk", "security-info", "software"];
    private static readonly string[] JobKeys = ["disk-cleanup", "remote-access", "restart", "security-scan", "time-sync"];
    private static readonly string[] WindowsOnlyKeys = ["device-info", "security-info", "software", "time-sync", "security-scan", "remote-access"];

    private static ServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Substitute.For<IProcessRunner>());
        services.AddWorkerModules();

        // Validating on build proves the composition has no missing registrations on this OS.
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    private static List<IWorkerModule> Modules(ServiceProvider provider) =>
        provider.GetServices<ICollector>().Cast<IWorkerModule>().Concat(provider.GetServices<IJob>().Cast<IWorkerModule>()).ToList();

    [Test]
    public void TheCompositionBuildsWithoutErrorsAndRegistersEveryModuleOnce()
    {
        using var provider = Build();

        var collectors = provider.GetServices<ICollector>().Select(c => c.Key).Order().ToList();
        var jobs = provider.GetServices<IJob>().Select(j => j.Key).Order().ToList();

        Assert.That(collectors, Is.EqualTo(CollectorKeys));
        Assert.That(jobs, Is.EqualTo(JobKeys));
    }

    [Test]
    public void ModulesWithoutAnImplementationForThisOs_AreReportedAsUnsupported()
    {
        using var provider = Build();

        var unsupported = Modules(provider).Where(module => !module.IsSupported).Select(module => module.Key).Order().ToList();

        if (OperatingSystem.IsWindows())
        {
            Assert.That(unsupported, Is.Empty);
        }
        else if (OperatingSystem.IsLinux())
        {
            Assert.That(unsupported, Is.EqualTo(WindowsOnlyKeys.Order()));
        }
        else
        {
            Assert.That(unsupported, Is.EqualTo(CollectorKeys.Concat(JobKeys).Order()));
        }
    }
}
