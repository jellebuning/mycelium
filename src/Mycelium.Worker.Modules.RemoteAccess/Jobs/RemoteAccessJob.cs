using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.RemoteAccess.Abstractions.Access;

namespace Mycelium.Worker.Modules.RemoteAccess.Jobs;

/// <summary>Unsupported when no implementation is registered for this OS.</summary>
public sealed class RemoteAccessJob(IRemoteAccessService? service = null) : Job<RemoteAccessResultDto>
{
    public const string ModuleKey = "remote-access";

    public override string Key => ModuleKey;

    public override bool IsSupported => service is not null;

    protected override string ResultPath => "remote-access/result";

    protected override Task<JobResult<RemoteAccessResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        var connection = service!.Start();
        return Task.FromResult<JobResult<RemoteAccessResultDto>>(new RemoteAccessResultDto(connection.Id));
    }
}
