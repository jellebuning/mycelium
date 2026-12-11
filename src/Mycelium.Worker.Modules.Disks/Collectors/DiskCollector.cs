using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Api;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Disks.Collectors;

/// <summary>Sends the disks of the device to the API.</summary>
public sealed class DiskCollector(IDiskReader reader, IDisksApi api) : ICollector
{
    public string Key => "disk";

    public async Task CollectAsync(CancellationToken cancellationToken)
        => await api.UpdateDisksAsync(await reader.ReadAsync(cancellationToken), cancellationToken);
}
