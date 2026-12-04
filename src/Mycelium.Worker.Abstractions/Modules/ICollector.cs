using Mycelium.Worker.Abstractions.Api;

namespace Mycelium.Worker.Abstractions.Modules;

/// <summary>Reads data from the device and sends it to the API through the module's typed endpoint. Has no run history.</summary>
public interface ICollector : IWorkerModule
{
    Task CollectAsync(IDeviceApiClient api, CancellationToken cancellationToken);
}
