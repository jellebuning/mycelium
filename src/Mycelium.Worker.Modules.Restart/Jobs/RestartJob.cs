using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Restart.Abstractions.Restarting;

namespace Mycelium.Worker.Modules.Restart.Jobs;

/// <summary>Unsupported when no implementation is registered for this OS.</summary>
public sealed class RestartJob(IDeviceRestarter? restarter = null) : Job<RestartResultDto>
{
    public const string ModuleKey = "restart";

    public override string Key => ModuleKey;

    public override bool IsSupported => restarter is not null;

    protected override string ResultPath => "restart/result";

    protected override Task<JobResult<RestartResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        // The restart is scheduled with a delay, so the result is reported before the device goes down.
        restarter!.ScheduleRestart();
        return Task.FromResult<JobResult<RestartResultDto>>(new RestartResultDto());
    }
}
