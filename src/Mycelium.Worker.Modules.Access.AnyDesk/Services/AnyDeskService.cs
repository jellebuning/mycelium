using System.ServiceProcess;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Access.Abstractions.Access;

namespace Mycelium.Worker.Modules.Access.AnyDesk.Services;

#pragma warning disable CA1416
/// <remarks>Stopping the service again after the session (inactivity detection) is not implemented yet; the old worker did not do it either.</remarks>
public sealed class AnyDeskService(IProcessRunner processRunner, IServiceControllerWrapper serviceController) : IRemoteAccessService
{
    private const string ExecutablePath = @"C:\Program Files (x86)\AnyDesk\AnyDesk.exe";
    private const string PowershellExe = @"C:\windows\system32\windowspowershell\v1.0\powershell.exe";

    public bool IsRunning => serviceController.Status == ServiceControllerStatus.Running;

    public async Task<ConnectionDetails> StartAsync(CancellationToken cancellationToken)
    {
        if (serviceController.Status != ServiceControllerStatus.Running)
        {
            serviceController.Start();
        }

        await serviceController.WaitForStatusAsync(ServiceControllerStatus.Running, TimeSpan.FromSeconds(7.5), cancellationToken);

        using var idProcess = processRunner.Start(PowershellExe, $"&'{ExecutablePath}'  --get-id | ForEach-Object {{ Write-Host $_ }}");
        var id = await idProcess.ReadLineAsync(cancellationToken) ?? throw new InvalidOperationException("AnyDesk id not found");

        return new ConnectionDetails { Id = id };
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (serviceController.Status != ServiceControllerStatus.Running)
        {
            return;
        }

        serviceController.Stop();
        await serviceController.WaitForStatusAsync(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(7.5), cancellationToken);
    }
}
