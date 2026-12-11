using System.ServiceProcess;

namespace Mycelium.Worker.Modules.Access.AnyDesk.Services;

public interface IServiceControllerWrapper
{
    ServiceControllerStatus Status { get; }
    void Start();
    void Stop();
    Task WaitForStatusAsync(ServiceControllerStatus status, TimeSpan timeout, CancellationToken cancellationToken);
}
