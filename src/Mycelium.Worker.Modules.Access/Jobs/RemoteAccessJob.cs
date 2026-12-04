using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Access.Abstractions.Access;

namespace Mycelium.Worker.Modules.Access.Jobs;

public sealed class RemoteAccessJob(IRemoteAccessService service, IDeviceApiClient api, TimeProvider clock) : Job<RemoteAccessResultDto>(api, clock)
{
    public const string ModuleKey = "remote-access";

    public override string Key => ModuleKey;

    protected override string ResultPath => "remote-access/result";

    protected override Task<JobResult<RemoteAccessResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        var connection = service.Start();
        return Task.FromResult<JobResult<RemoteAccessResultDto>>(new RemoteAccessResultDto(connection.Id));
    }
}
