using System.Reflection;
using Mycelium.Api.Endpoints.Abstractions;
using NUnit.Framework;

namespace Mycelium.Architecture.Tests;

public class FeatureTypeRules
{
    private static readonly Assembly[] FeatureAssemblies =
    [
        Assembly.Load("Mycelium.Api.Features.Devices"),
        Assembly.Load("Mycelium.Api.Features.Jobs"),
        Assembly.Load("Mycelium.Api.Features.Identity"),
        Assembly.Load("Mycelium.Api.Features.Organisations")
    ];

    private static readonly string[] ForbiddenAssemblies =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore.Authentication.JwtBearer",
        "Microsoft.AspNetCore.SignalR.Client",
        "BCrypt.Net-Next",
        "Mycelium.Api.Persistence.EfCore",
        "Mycelium.Api.Messaging.SignalR",
        "Mycelium.Api.Authentication",
        "Mycelium.Api.Endpoints"
    ];

    public static IEnumerable<Assembly> Assemblies() => FeatureAssemblies;

    [TestCaseSource(nameof(Assemblies))]
    public void FeatureAssembly_DoesNotReferenceImplementationAssemblies(Assembly assembly)
    {
        var referenced = assembly.GetReferencedAssemblies().Select(name => name.Name).ToList();

        Assert.That(referenced.Intersect(ForbiddenAssemblies), Is.Empty, $"{assembly.GetName().Name} depends on an implementation assembly.");
    }

    [TestCaseSource(nameof(Assemblies))]
    public void Endpoints_AreSealed(Assembly assembly)
    {
        var endpoints = assembly.GetTypes().Where(type => type is { IsAbstract: false, IsInterface: false } && typeof(IEndpoint).IsAssignableFrom(type));

        Assert.That(endpoints.Where(type => !type.IsSealed), Is.Empty);
    }

    [TestCaseSource(nameof(Assemblies))]
    public void Handlers_AreSealed(Assembly assembly)
    {
        var handlers = assembly.GetTypes().Where(IsHandler);

        Assert.That(handlers.Where(type => !type.IsSealed), Is.Empty);
    }

    [TestCaseSource(nameof(Assemblies))]
    public void EveryUseCaseNamespace_FollowsTheVersionedFolderConvention(Assembly assembly)
    {
        var useCaseTypes = assembly.GetTypes().Where(type => IsHandler(type) || typeof(IEndpoint).IsAssignableFrom(type));
        var assemblyName = assembly.GetName().Name!;

        Assert.That(
            useCaseTypes.Where(type => type.Namespace is null || !type.Namespace.StartsWith($"{assemblyName}.v", StringComparison.Ordinal)),
            Is.Empty,
            $"Use cases in {assemblyName} must live under {assemblyName}.v<N>.<UseCase>.");
    }

    [TestCaseSource(nameof(Assemblies))]
    public void EachUseCaseFolder_HasExactlyOneHandler(Assembly assembly)
    {
        var handlersPerNamespace = assembly.GetTypes().Where(IsHandler).GroupBy(type => type.Namespace);

        Assert.That(handlersPerNamespace.Where(group => group.Count() != 1).Select(group => group.Key), Is.Empty);
    }

    private static bool IsHandler(Type type) =>
        type is { IsAbstract: false, IsInterface: false }
        && type.GetInterfaces().Any(contract =>
            contract.IsGenericType
            && contract.GetGenericTypeDefinition().FullName is "Mediator.ICommandHandler`2" or "Mediator.IQueryHandler`2");
}
