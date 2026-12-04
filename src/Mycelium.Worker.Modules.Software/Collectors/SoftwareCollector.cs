using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Software.Collectors;

/// <summary>Sends the installed software of the device to the API. Unsupported when no reader is registered for this OS.</summary>
public sealed class SoftwareCollector(ISoftwareReader? reader = null) : ICollector
{
    public const string ModuleKey = "software";

    public string Key => ModuleKey;

    public bool IsSupported => reader is not null;

    public async Task CollectAsync(IDeviceApiClient api, CancellationToken cancellationToken)
    {
        if (reader is null)
        {
            throw new InvalidOperationException("The software module is not supported on this platform.");
        }

        await api.PutAsync("software", reader.Read(), cancellationToken);
    }
}
