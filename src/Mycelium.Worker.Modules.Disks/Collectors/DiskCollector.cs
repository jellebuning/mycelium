using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Disks.Collectors;

/// <summary>Sends the disks of the device to the API.</summary>
public sealed class DiskCollector(IDiskReader reader, IDeviceApiClient api) : ICollector
{
    public const string ModuleKey = "disk";

    public string Key => ModuleKey;

    public async Task CollectAsync(CancellationToken cancellationToken)
        => await api.PutAsync("disks", reader.Read(), cancellationToken);
}
