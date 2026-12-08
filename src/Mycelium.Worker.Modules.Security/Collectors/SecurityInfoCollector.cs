using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Security.Api;
using Mycelium.Worker.Modules.Security.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Security.Collectors;

/// <summary>Sends the security status of the device to the API.</summary>
public sealed class SecurityInfoCollector(ISecurityInfoReader reader, ISecurityApi api) : ICollector
{
    public string Key => "security-info";

    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        await api.UpdateSecurityAsync(reader.Read(), cancellationToken);
    }
}
