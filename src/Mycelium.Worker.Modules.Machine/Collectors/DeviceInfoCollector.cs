using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Machine.Abstractions.Reading;

namespace Mycelium.Worker.Modules.Machine.Collectors;

/// <summary>Sends the hardware and OS information of the device to the API.</summary>
public sealed class DeviceInfoCollector(IDeviceInfoReader reader, IDeviceApiClient api) : ICollector
{
    public const string ModuleKey = "device-info";

    public string Key => ModuleKey;

    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        await api.PutAsync("", reader.Read(), cancellationToken);
    }
}
