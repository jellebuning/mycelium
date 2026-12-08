using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Software.Collectors;

/// <summary>Sends the installed software of the device to the API.</summary>
public sealed class SoftwareCollector(ISoftwareReader reader, IDeviceApiClient api) : ICollector
{
    public string Key => "software";

    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        await api.PutAsync("software", reader.Read(), cancellationToken);
    }
}
