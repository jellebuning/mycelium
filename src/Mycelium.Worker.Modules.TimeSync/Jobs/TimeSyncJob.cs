using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;

namespace Mycelium.Worker.Modules.Machine.Jobs;

public sealed class TimeSyncJob(ITimeSynchronizer synchronizer, IDeviceApiClient api, TimeProvider clock) : Job<TimeSyncResultDto>(api, clock)
{
    public const string ModuleKey = "time-sync";

    public override string Key => ModuleKey;

    protected override string ResultPath => "time-sync/result";

    protected override async Task<JobResult<TimeSyncResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        await synchronizer.SynchronizeAsync(cancellationToken);
        return new TimeSyncResultDto();
    }
}
