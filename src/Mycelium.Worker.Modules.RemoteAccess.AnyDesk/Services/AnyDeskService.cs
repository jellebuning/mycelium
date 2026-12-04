using System.ServiceProcess;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.RemoteAccess.Abstractions.Access;

namespace Mycelium.Worker.Modules.RemoteAccess.AnyDesk.Services;

#pragma warning disable CA1416
/// <remarks>Stopping the service again after the session (inactivity detection) is not implemented yet; the old worker did not do it either.</remarks>
public sealed class AnyDeskService(IProcessRunner processRunner, IServiceControllerWrapper serviceController) : IRemoteAccessService
{
    private const string ExecutablePath = @"C:\Program Files (x86)\AnyDesk\AnyDesk.exe";
    private const string PowershellExe = @"C:\windows\system32\windowspowershell\v1.0\powershell.exe";

    public bool IsRunning => serviceController.Status == ServiceControllerStatus.Running;

    public ConnectionDetails Start()
    {
        if (serviceController.Status != ServiceControllerStatus.Running)
        {
            serviceController.Start();
        }

        serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(7.5));

        using var idProcess = processRunner.Start(PowershellExe, $"&'{ExecutablePath}'  --get-id | ForEach-Object {{ Write-Host $_ }}");
        var id = idProcess.ReadLine() ?? throw new InvalidOperationException("AnyDesk id not found");

        return new ConnectionDetails { Id = id };
    }

    public void Stop()
    {
        if (serviceController.Status != ServiceControllerStatus.Running)
        {
            return;
        }

        serviceController.Stop();
        serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(7.5));
    }
}
