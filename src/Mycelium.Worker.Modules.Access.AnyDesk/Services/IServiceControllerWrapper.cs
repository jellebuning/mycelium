using System.ServiceProcess;

namespace Mycelium.Worker.Modules.Access.AnyDesk.Services;

public interface IServiceControllerWrapper
{
    ServiceControllerStatus Status { get; }
    void Start();
    void Stop();
    void WaitForStatus(ServiceControllerStatus status, TimeSpan timeout);
}
