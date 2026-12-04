using NUnit.Framework;

namespace Mycelium.Architecture.Tests;

public class WorkerArchitectureRules
{
    private const string Host = "Mycelium.Worker";
    private const string ModulePrefix = "Mycelium.Worker.Modules.";

    private static IEnumerable<SourceProject> WorkerProjects() =>
        SolutionModel.Projects.Where(project => project.Name == Host || project.Name.StartsWith("Mycelium.Worker.", StringComparison.Ordinal));

    private static IEnumerable<SourceProject> ModuleProjects() =>
        SolutionModel.Projects.Where(project => project.Name.StartsWith(ModulePrefix, StringComparison.Ordinal));

    public static IEnumerable<string> ModuleProjectNames() => ModuleProjects().Select(project => project.Name);

    private static string ModuleOf(string projectName) => projectName[ModulePrefix.Length..].Split('.')[0];

    private static bool IsImplementation(string projectName) =>
        (projectName.StartsWith(ModulePrefix, StringComparison.Ordinal) && !projectName.EndsWith(".Abstractions", StringComparison.Ordinal))
        || projectName.StartsWith("Mycelium.Worker.Platform.", StringComparison.Ordinal)
        || projectName is "Mycelium.Worker.Runtime" or "Mycelium.Worker.Connectivity";

    [Test]
    public void TheSolutionContainsTheWorkerHostAndItsKernel()
    {
        var names = WorkerProjects().Select(project => project.Name).ToList();

        Assert.That(names, Is.SupersetOf(new[] { Host, "Mycelium.Worker.Abstractions", "Mycelium.Worker.Runtime", "Mycelium.Worker.Connectivity" }));
    }

    [Test]
    public void NoProjectIsCalledCommonOrCore()
    {
        var offenders = SolutionModel.Projects.Where(project => project.Name.Split('.').Intersect(new[] { "Common", "Core" }).Any());

        Assert.That(offenders.Select(project => project.Name), Is.Empty, "Shared code belongs in a module or in Mycelium.Worker.Abstractions, not in a Common/Core project.");
    }

    [Test]
    public void WorkerProjects_ShareOnlyContractsWithTheApi()
    {
        foreach (var worker in WorkerProjects())
        {
            Assert.That(worker.ProjectReferences.Where(reference => reference.StartsWith("Mycelium.Api.", StringComparison.Ordinal)), Is.Empty, $"{worker.Name} must not depend on the API.");
        }
    }

    [Test]
    public void ApiProjects_DoNotReferenceWorkerProjects()
    {
        foreach (var project in SolutionModel.Projects.Where(project => project.Name.StartsWith("Mycelium.Api", StringComparison.Ordinal)))
        {
            Assert.That(project.ProjectReferences.Where(reference => reference.StartsWith("Mycelium.Worker", StringComparison.Ordinal)), Is.Empty, $"{project.Name} must not depend on the worker.");
        }
    }

    [Test]
    public void WorkerAbstractions_ReferenceOnlyContracts()
    {
        Assert.That(SolutionModel.Get("Mycelium.Worker.Abstractions").ProjectReferences, Is.EqualTo(new[] { "Mycelium.Contracts" }));
    }

    [Test]
    public void Runtime_ReferencesOnlyTheKernelAbstractionsAndContracts()
    {
        Assert.That(SolutionModel.Get("Mycelium.Worker.Runtime").ProjectReferences, Is.SubsetOf(new[] { "Mycelium.Worker.Abstractions", "Mycelium.Contracts" }));
    }

    [Test]
    public void Connectivity_ReferencesOnlyTheRuntimeTheKernelAbstractionsAndContracts()
    {
        Assert.That(
            SolutionModel.Get("Mycelium.Worker.Connectivity").ProjectReferences,
            Is.SubsetOf(new[] { "Mycelium.Worker.Abstractions", "Mycelium.Worker.Runtime", "Mycelium.Contracts" }));
    }

    [TestCaseSource(nameof(ModuleProjectNames))]
    public void ModuleProject_ReferencesOnlyItsOwnModuleAndAbstractionsTheKernelAbstractionsAndContracts(string project)
    {
        var allowed = new[] { "Mycelium.Contracts", "Mycelium.Worker.Abstractions", $"{ModulePrefix}{ModuleOf(project)}.Abstractions", $"{ModulePrefix}{ModuleOf(project)}" };

        Assert.That(SolutionModel.Get(project).ProjectReferences, Is.SubsetOf(allowed), $"{project} may only reference its own module, its own Abstractions, Mycelium.Worker.Abstractions and Mycelium.Contracts.");
    }

    [Test]
    public void ModuleAbstractions_ReferenceNoImplementations()
    {
        foreach (var project in ModuleProjects().Where(project => project.Name.EndsWith(".Abstractions", StringComparison.Ordinal)))
        {
            Assert.That(project.ProjectReferences, Is.SubsetOf(new[] { "Mycelium.Contracts", "Mycelium.Worker.Abstractions" }), $"{project.Name} references more than the contracts and the kernel abstractions.");
        }
    }

    [Test]
    public void OnlyTheHostReferencesImplementationProjects()
    {
        foreach (var project in WorkerProjects().Where(project => project.Name != Host))
        {
            Assert.That(project.ProjectReferences.Where(IsImplementation).Except(AllowedKernelReferences(project.Name)), Is.Empty, $"{project.Name} references an implementation project; only {Host} may.");
        }
    }

    // Connectivity depends on the runtime (it hands commands to it); nothing else is allowed.
    // A platform project registers its module, so it may reference that module project.
    private static IEnumerable<string> AllowedKernelReferences(string project) =>
        project == "Mycelium.Worker.Connectivity" ? ["Mycelium.Worker.Runtime"]
        : project.StartsWith(ModulePrefix, StringComparison.Ordinal) ? [$"{ModulePrefix}{ModuleOf(project)}"]
        : [];

    [Test]
    public void EveryModuleHasItsOwnAbstractionsProject()
    {
        var modules = ModuleProjects().Select(project => ModuleOf(project.Name)).Distinct();

        foreach (var module in modules)
        {
            Assert.That(SolutionModel.Projects.Select(project => project.Name), Does.Contain($"{ModulePrefix}{module}.Abstractions"), $"Module {module} has no Abstractions project.");
        }
    }
}
