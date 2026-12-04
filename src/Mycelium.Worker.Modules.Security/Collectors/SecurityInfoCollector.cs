using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Security.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Security.Collectors;

/// <summary>Sends the security status of the device to the API.</summary>
public sealed class SecurityInfoCollector(ISecurityInfoReader reader, IDeviceApiClient api) : ICollector
{
    public const string ModuleKey = "security-info";

    public string Key => ModuleKey;

    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        await api.PutAsync("security", reader.Read(), cancellationToken);
    }
}
