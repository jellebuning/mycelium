using System.ServiceProcess;

namespace Mycelium.Worker.Modules.Access.AnyDesk.Services;

#pragma warning disable CA1416
public sealed class ServiceControllerWrapper(string serviceName) : IServiceControllerWrapper
{
    private readonly ServiceController _serviceController = new(serviceName);

    public ServiceControllerStatus Status => _serviceController.Status;

    public void Start() => _serviceController.Start();

    public void Stop() => _serviceController.Stop();

    // ServiceController has no async wait, so the blocking wait runs on a pool thread instead of the caller's.
    public Task WaitForStatusAsync(ServiceControllerStatus status, TimeSpan timeout, CancellationToken cancellationToken) =>
        Task.Run(() => _serviceController.WaitForStatus(status, timeout), cancellationToken);
}
