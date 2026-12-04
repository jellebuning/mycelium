using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;

namespace Mycelium.Worker.Modules.Machine.Jobs;

public sealed class RestartJob(IDeviceRestarter restarter, IDeviceApiClient api, TimeProvider clock) : Job<RestartResultDto>(api, clock)
{
    public const string ModuleKey = "restart";

    public override string Key => ModuleKey;

    protected override string ResultPath => "restart/result";

    protected override Task<JobResult<RestartResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        // The restart is scheduled with a delay, so the result is reported before the device goes down.
        restarter.ScheduleRestart();
        return Task.FromResult<JobResult<RestartResultDto>>(new RestartResultDto());
    }
}
