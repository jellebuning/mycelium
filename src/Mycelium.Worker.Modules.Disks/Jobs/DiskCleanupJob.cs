using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;

namespace Mycelium.Worker.Modules.Disks.Jobs;

/// <summary>Deletes old temporary files.</summary>
public sealed class DiskCleanupJob(IDiskCleaner cleaner) : Job<DiskCleanupResultDto>
{
    /// <summary>
    /// The generic run command carries only run id and key, so the parameters the old per-command message
    /// carried are fixed here (issue #142 safety rule: never delete files younger than the minimum age).
    /// </summary>
    public static readonly DiskCleanupOptions Options = new(TimeSpan.FromHours(24), TimeSpan.FromDays(7));

    public override string Key => "disk-cleanup";

    public override async Task<DiskCleanupResultDto> RunAsync(CancellationToken cancellationToken)
    {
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
