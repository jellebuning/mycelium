namespace Mycelium.Worker.Abstractions.Modules;

/// <summary>Something the worker can run. Shared base of <see cref="ICollector"/> and <see cref="Jobs.IJob"/>.</summary>
public interface IWorkerModule
{
    /// <summary>Stable key matching the job definition stored in the API (for example "disk-cleanup").</summary>
    string Key { get; }
}
