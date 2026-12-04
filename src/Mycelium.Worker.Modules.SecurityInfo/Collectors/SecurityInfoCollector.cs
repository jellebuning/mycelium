using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.SecurityInfo.Abstractions.Reading;

namespace Mycelium.Worker.Modules.SecurityInfo.Collectors;

/// <summary>Sends the security status of the device to the API. Unsupported when no reader is registered for this OS.</summary>
public sealed class SecurityInfoCollector(ISecurityInfoReader? reader = null) : ICollector
{
    public const string ModuleKey = "security-info";

    public string Key => ModuleKey;

    public bool IsSupported => reader is not null;

    public async Task CollectAsync(IDeviceApiClient api, CancellationToken cancellationToken)
    {
        if (reader is null)
        {
            throw new InvalidOperationException("The security-info module is not supported on this platform.");
        }

        await api.PutAsync("security", reader.Read(), cancellationToken);
    }
}
