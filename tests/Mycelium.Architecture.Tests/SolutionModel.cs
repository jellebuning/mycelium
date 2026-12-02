using System.Xml.Linq;

namespace Mycelium.Architecture.Tests;

internal sealed record SourceProject(string Name, IReadOnlyList<string> ProjectReferences, IReadOnlyList<string> PackageReferences);

internal static class SolutionModel
{
    private static readonly Lazy<IReadOnlyList<SourceProject>> SourceProjects = new(Load);

    public static IReadOnlyList<SourceProject> Projects => SourceProjects.Value;

    public static SourceProject Get(string name) =>
        Projects.SingleOrDefault(project => project.Name == name)
        ?? throw new InvalidOperationException($"Project {name} was not found under src.");

    public static IEnumerable<string> FeatureNames() =>
        Projects.Where(project => project.Name.StartsWith("Mycelium.Api.Features.", StringComparison.Ordinal)).Select(project => project.Name);

    private static IReadOnlyList<SourceProject> Load()
    {
        var root = FindSolutionRoot();
        return Directory.GetFiles(Path.Combine(root, "src"), "*.csproj", SearchOption.AllDirectories)
            .Select(Parse)
            .OrderBy(project => project.Name, StringComparer.Ordinal)
            .ToList();
    }

    private static SourceProject Parse(string path)
    {
        var document = XDocument.Load(path);
        var references = document.Descendants("ProjectReference")
            .Select(element => Path.GetFileNameWithoutExtension((string)element.Attribute("Include")!))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
        var packages = document.Descendants("PackageReference")
            .Select(element => (string)element.Attribute("Include")!)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        return new SourceProject(Path.GetFileNameWithoutExtension(path), references, packages);
    }

    private static string FindSolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Mycelium.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Mycelium.slnx was not found above the test output directory.");
    }
}
