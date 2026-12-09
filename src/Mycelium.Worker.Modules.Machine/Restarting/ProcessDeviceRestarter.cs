using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;

namespace Mycelium.Worker.Modules.Machine.Restarting;

/// <summary>Schedules the restart by running the shutdown command of the OS; the platform project supplies the command.</summary>
public sealed class ProcessDeviceRestarter(IProcessRunner processRunner, string fileName, string arguments) : IDeviceRestarter
{
    public async Task ScheduleRestartAsync(CancellationToken cancellationToken)
    {
        using var handle = processRunner.Start(fileName, arguments);
        await handle.WaitForExitAsync(cancellationToken);
        if (handle.ExitCode != 0)
        {
            throw new InvalidOperationException($"Scheduling the restart failed with exit code {handle.ExitCode}.");
        }
    }
}
