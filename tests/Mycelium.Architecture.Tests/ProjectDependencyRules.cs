using NUnit.Framework;

namespace Mycelium.Architecture.Tests;

public class ProjectDependencyRules
{
    private static readonly string[] ImplementationProjects =
    [
        "Mycelium.Api.Persistence.EfCore",
        "Mycelium.Api.Messaging.SignalR",
        "Mycelium.Api.Endpoints",
        "Mycelium.Api.Authentication"
    ];

    private static readonly string[] AllowedFeatureReferences =
    [
        "Mycelium.Api.Endpoints.Abstractions",
        "Mycelium.Api.Authentication.Abstractions",
        "Mycelium.Api.Persistence",
        "Mycelium.Api.Persistence.Abstractions",
        "Mycelium.Api.Messaging.Abstractions",
        "Mycelium.Contracts"
    ];

    private static readonly string[] ForbiddenFeaturePackages =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.EntityFrameworkCore.SqlServer",
        "Microsoft.AspNetCore.Authentication.JwtBearer",
        "Microsoft.AspNetCore.SignalR.Client",
        "BCrypt.Net-Next",
        "Otp.NET"
    ];

    public static IEnumerable<string> Features() => SolutionModel.FeatureNames();

    [Test]
    public void TheSolutionContainsTheExpectedFeatures()
    {
        Assert.That(Features(), Is.SupersetOf(new[]
        {
            "Mycelium.Api.Features.Devices",
            "Mycelium.Api.Features.Identity",
            "Mycelium.Api.Features.Organisations"
        }));
    }

    [Test]
    public void Contracts_ReferencesNothing()
    {
        var contracts = SolutionModel.Get("Mycelium.Contracts");

        Assert.That(contracts.ProjectReferences, Is.Empty);
        Assert.That(contracts.PackageReferences, Is.Empty);
    }

    [Test]
    public void Entities_ReferenceNothing_NotEvenEntityFramework()
    {
        var entities = SolutionModel.Get("Mycelium.Api.Persistence");

        Assert.That(entities.ProjectReferences, Is.Empty);
        Assert.That(entities.PackageReferences, Is.Empty);
    }

    [Test]
    public void PersistenceAbstractions_ReferenceOnlyTheEntities()
    {
        Assert.That(SolutionModel.Get("Mycelium.Api.Persistence.Abstractions").ProjectReferences, Is.EqualTo(new[] { "Mycelium.Api.Persistence" }));
    }

    [Test]
    public void PersistenceEfCore_ReferencesOnlyTheEntitiesAndTheirAbstractions()
    {
        Assert.That(
            SolutionModel.Get("Mycelium.Api.Persistence.EfCore").ProjectReferences,
            Is.EquivalentTo(new[] { "Mycelium.Api.Persistence", "Mycelium.Api.Persistence.Abstractions" }));
    }

    [TestCaseSource(nameof(Features))]
    public void Feature_ReferencesOnlyAbstractionsAndContracts(string feature)
    {
        var references = SolutionModel.Get(feature).ProjectReferences;

        Assert.That(references, Is.SubsetOf(AllowedFeatureReferences), $"{feature} references a project it must not depend on.");
    }

    [TestCaseSource(nameof(Features))]
    public void Feature_NeverReferencesAnotherFeature(string feature)
    {
        var references = SolutionModel.Get(feature).ProjectReferences;

        Assert.That(references.Where(reference => reference.StartsWith("Mycelium.Api.Features.", StringComparison.Ordinal)), Is.Empty);
    }

    [TestCaseSource(nameof(Features))]
    public void Feature_HasNoDatabaseCryptoOrTransportPackages(string feature)
    {
        var packages = SolutionModel.Get(feature).PackageReferences;

        Assert.That(packages.Intersect(ForbiddenFeaturePackages), Is.Empty);
    }

    [Test]
    public void AbstractionsProjects_DoNotReferenceImplementations()
    {
        var abstractions = SolutionModel.Projects.Where(project => project.Name.EndsWith(".Abstractions", StringComparison.Ordinal));

        foreach (var project in abstractions)
        {
            Assert.That(project.ProjectReferences.Intersect(ImplementationProjects), Is.Empty, $"{project.Name} references an implementation project.");
        }
    }

    [Test]
    public void OnlyTheHostReferencesImplementationProjects()
    {
        foreach (var project in SolutionModel.Projects.Where(project => project.Name != "Mycelium.Api"))
        {
            Assert.That(
                project.ProjectReferences.Intersect(ImplementationProjects),
                Is.Empty,
                $"{project.Name} references an implementation project; only the host may.");
        }
    }

    [Test]
    public void WorkerProjects_DoNotReferenceApiProjects()
    {
        var workers = SolutionModel.Projects.Where(project => project.Name.StartsWith("Mycelium.WorkerService", StringComparison.Ordinal));

        foreach (var worker in workers)
        {
            Assert.That(
                worker.ProjectReferences.Where(reference => reference.StartsWith("Mycelium.Api.", StringComparison.Ordinal)),
                Is.Empty,
                $"{worker.Name} must share only Mycelium.Contracts with the API.");
        }
    }

    [Test]
    public void ApiProjects_DoNotReferenceWorkerProjects()
    {
        var apiProjects = SolutionModel.Projects.Where(project => project.Name.StartsWith("Mycelium.Api", StringComparison.Ordinal));

        foreach (var project in apiProjects)
        {
            Assert.That(
                project.ProjectReferences.Where(reference => reference.StartsWith("Mycelium.WorkerService", StringComparison.Ordinal)),
                Is.Empty,
                $"{project.Name} must not depend on the worker.");
        }
    }
}
