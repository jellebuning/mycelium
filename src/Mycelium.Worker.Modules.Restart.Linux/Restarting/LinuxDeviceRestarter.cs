using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Restart.Abstractions.Restarting;

namespace Mycelium.Worker.Modules.Restart.Linux.Restarting;

public sealed class LinuxDeviceRestarter(IProcessRunner processRunner) : IDeviceRestarter
{
    public void ScheduleRestart()
    {
        using var handle = processRunner.Start("shutdown", "-r +1 \"Restart requested from Mycelium\"");
        handle.WaitForExit();
        if (handle.ExitCode != 0)
        {
            throw new InvalidOperationException($"Scheduling the restart failed with exit code {handle.ExitCode}.");
        }
    }
}
