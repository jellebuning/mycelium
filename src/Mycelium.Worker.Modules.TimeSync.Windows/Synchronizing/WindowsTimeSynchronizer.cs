using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.TimeSync.Abstractions.Synchronizing;

namespace Mycelium.Worker.Modules.TimeSync.Windows.Synchronizing;

public class WindowsTimeSynchronizer(IProcessRunner processRunner) : ITimeSynchronizer
{
    public async Task SynchronizeAsync(CancellationToken cancellationToken)
    {
        var psTimeScript = "Set-Service w32time -StartupType manual" + Environment.NewLine;
        psTimeScript += "Start-Service -Name 'w32time'" + Environment.NewLine;
        psTimeScript += "w32tm /config /syncfromflags:manual '/manualpeerlist:0.pool.ntp.org,0x1 1.pool.ntp.org,0x1 2.pool.ntp.org,0x1 3.pool.ntp.org,0x1' / reliable:yes" + Environment.NewLine;
        psTimeScript += "w32tm /config /update" + Environment.NewLine;
        psTimeScript += "w32tm /resync /force" + Environment.NewLine;
        psTimeScript += "Set-Service w32time -StartupType disabled" + Environment.NewLine;

        using var handle = processRunner.Start("C:\\windows\\system32\\windowspowershell\\v1.0\\powershell.exe", psTimeScript);
        await handle.WaitForExitAsync(cancellationToken);
    }
}
