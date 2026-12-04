namespace Mycelium.Worker.Abstractions.Windows;

/// <summary>Windows Management Instrumentation queries. Implemented by the Windows platform project.</summary>
public interface IWmiQueryService
{
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string query, string? scope = null);
}
