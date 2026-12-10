using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.Abstractions.Repositories;

/// <summary>
/// Run history of one job type. Every job type stores its runs in its own table with its own typed result,
/// so each has a repository; the generic job features find the right one by <see cref="Key"/>.
/// </summary>
public interface IJobRunRepository
{
    string Key { get; }

    /// <summary>Creates a run in status Pending (a command was accepted and sent to the device).</summary>
    Task<IJobRun> AddPendingAsync(int deviceId, DateTime utcNow, CancellationToken cancellationToken = default);

    Task<IJobRun?> GetAsync(int deviceId, int runId, CancellationToken cancellationToken = default);

    /// <summary>True when the device has a run that is still Pending or Running.</summary>
    Task<bool> HasActiveRunAsync(int deviceId, CancellationToken cancellationToken = default);

    /// <summary>Runs still Pending or Running that were started before <paramref name="startedBefore"/>.</summary>
    Task<List<IJobRun>> GetUnfinishedAsync(DateTime startedBefore, CancellationToken cancellationToken = default);

    /// <summary>Runs of the device that are still Pending and were created after <paramref name="createdAfter"/>.</summary>
    Task<List<IJobRun>> GetPendingAsync(int deviceId, DateTime createdAfter, CancellationToken cancellationToken = default);
}
