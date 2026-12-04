using Mycelium.Worker.Abstractions.Jobs;

namespace Mycelium.Worker.Abstractions.Modules;

/// <summary>Something the worker can run. Shared base of <see cref="ICollector"/> and <see cref="IJob"/>.</summary>
public interface IWorkerModule
{
    /// <summary>Stable key matching the job definition stored in the API (for example "disk-cleanup").</summary>
    string Key { get; }

    /// <summary>
    /// False when there is no implementation for the current OS. An unsupported module is reported as such
    /// and never runs.
    /// </summary>
    bool IsSupported { get; }
}
