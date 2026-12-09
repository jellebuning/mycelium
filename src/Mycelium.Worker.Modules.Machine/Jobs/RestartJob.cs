using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;

namespace Mycelium.Worker.Modules.Machine.Jobs;

public sealed class RestartJob(IDeviceRestarter restarter) : Job<RestartResultDto>
{
    public override string Key => "restart";

    public override async Task<RestartResultDto> RunAsync(CancellationToken cancellationToken)
    {
        // The restart is scheduled with a delay, so the result is reported before the device goes down.
        await restarter.ScheduleRestartAsync(cancellationToken);
        return new RestartResultDto();
    }
}
