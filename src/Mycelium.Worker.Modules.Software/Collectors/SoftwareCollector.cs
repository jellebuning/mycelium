using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Software.Api;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Software.Collectors;

/// <summary>Sends the installed software of the device to the API.</summary>
public sealed class SoftwareCollector(ISoftwareReader reader, ISoftwareApi api) : ICollector
{
    public string Key => "software";

    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        await api.UpdateSoftwareAsync(reader.Read(), cancellationToken);
    }
}
