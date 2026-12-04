using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.DeviceInfo.Abstractions.Reading;

namespace Mycelium.Worker.Modules.DeviceInfo.Collectors;

/// <summary>Sends the hardware and OS information of the device to the API. Unsupported when no reader is registered for this OS.</summary>
public sealed class DeviceInfoCollector(IDeviceInfoReader? reader = null) : ICollector
{
    public const string ModuleKey = "device-info";

    public string Key => ModuleKey;

    public bool IsSupported => reader is not null;

    public async Task CollectAsync(IDeviceApiClient api, CancellationToken cancellationToken)
    {
        if (reader is null)
        {
            throw new InvalidOperationException("The device-info module is not supported on this platform.");
        }

        await api.PutAsync("", reader.Read(), cancellationToken);
    }
}
