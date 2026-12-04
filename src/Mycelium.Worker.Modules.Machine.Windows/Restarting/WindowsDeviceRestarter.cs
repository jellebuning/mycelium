using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;

namespace Mycelium.Worker.Modules.Machine.Windows.Restarting;

public sealed class WindowsDeviceRestarter(IProcessRunner processRunner) : IDeviceRestarter
{
    public void ScheduleRestart()
    {
        using var handle = processRunner.Start("shutdown.exe", "/r /t 10 /c \"Restart requested from Mycelium\"");
        handle.WaitForExit();
        if (handle.ExitCode != 0)
        {
            throw new InvalidOperationException($"Scheduling the restart failed with exit code {handle.ExitCode}.");
        }
    }
}
