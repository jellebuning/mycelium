using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;

namespace Mycelium.Worker.Modules.Disks.Jobs;

/// <summary>Deletes old temporary files. Unsupported when no cleaner is registered for this OS.</summary>
public sealed class DiskCleanupJob(IDiskCleaner cleaner, IDeviceApiClient api, TimeProvider clock) : Job<DiskCleanupResultDto>(api, clock)
{
    public const string JobKey = "disk-cleanup";

    /// <summary>
    /// The generic run command carries only run id and key, so the parameters the old per-command message
    /// carried are fixed here (issue #142 safety rule: never delete files younger than the minimum age).
    /// </summary>
    public static readonly DiskCleanupOptions Options = new(TimeSpan.FromHours(24), TimeSpan.FromDays(7));

    public override string Key => JobKey;

    protected override string ResultPath => "disk-cleanup/result";

    protected override async Task<JobResult<DiskCleanupResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        if (cleaner is null)
        {
            return Error.Failure("DiskCleanup.Unsupported", "Disk cleanup is not supported on this platform.");
        }

        try
        {
            return await cleaner.Clean(Options, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new DiskCleanupResultDto([new DiskCleanupTargetDto("cleanup", 0, 0, 0, [ex.Message])]);
        }
    }
}
