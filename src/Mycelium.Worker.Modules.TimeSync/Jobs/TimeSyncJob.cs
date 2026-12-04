using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.TimeSync.Abstractions.Synchronizing;

namespace Mycelium.Worker.Modules.TimeSync.Jobs;

/// <summary>Unsupported when no implementation is registered for this OS.</summary>
public sealed class TimeSyncJob(ITimeSynchronizer? synchronizer = null) : Job<TimeSyncResultDto>
{
    public const string ModuleKey = "time-sync";

    public override string Key => ModuleKey;

    public override bool IsSupported => synchronizer is not null;

    protected override string ResultPath => "time-sync/result";

    protected override async Task<JobResult<TimeSyncResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        await synchronizer!.SynchronizeAsync(cancellationToken);
        return new TimeSyncResultDto();
    }
}
