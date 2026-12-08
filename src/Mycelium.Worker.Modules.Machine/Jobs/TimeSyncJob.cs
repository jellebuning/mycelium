using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;

namespace Mycelium.Worker.Modules.Machine.Jobs;

public sealed class TimeSyncJob(ITimeSynchronizer synchronizer) : Job<TimeSyncResultDto>
{
    public override string Key => "time-sync";

    public override async Task<TimeSyncResultDto> RunAsync(CancellationToken cancellationToken)
    {
        await synchronizer.SynchronizeAsync(cancellationToken);
        return new TimeSyncResultDto();
    }
}
