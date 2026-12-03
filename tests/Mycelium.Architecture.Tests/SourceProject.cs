namespace Mycelium.Architecture.Tests;

internal sealed record SourceProject(string Name, IReadOnlyList<string> ProjectReferences, IReadOnlyList<string> PackageReferences);
