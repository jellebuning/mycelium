using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Access.Abstractions.Access;

namespace Mycelium.Worker.Modules.Access.Jobs;

public sealed class RemoteAccessJob(IRemoteAccessService service) : Job<RemoteAccessResultDto>
{
    public override string Key => "remote-access";

    public override Task<RemoteAccessResultDto> RunAsync(CancellationToken cancellationToken)
    {
        var connection = service.Start();
        return Task.FromResult(new RemoteAccessResultDto(connection.Id));
    }
}
