using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disk.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Disk.Collectors;

/// <summary>Sends the disks of the device to the API. Unsupported when no reader is registered for this OS.</summary>
public sealed class DiskCollector(IDiskReader? reader = null) : ICollector
{
    public const string ModuleKey = "disk";

    public string Key => ModuleKey;

    public bool IsSupported => reader is not null;

    public async Task CollectAsync(IDeviceApiClient api, CancellationToken cancellationToken)
    {
        if (reader is null)
        {
            throw new InvalidOperationException("The disk module is not supported on this platform.");
        }

        await api.PutAsync("disks", reader.Read(), cancellationToken);
    }
}
