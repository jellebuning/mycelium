using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Worker.Runtime.Api;

/// <summary>Reports whether a module is supported on this device and how its last runs went.</summary>
public interface IModuleStatusApi
{
    Task ReportAsync(ModuleStatusDto status, CancellationToken cancellationToken);
}
