namespace Mycelium.Worker.Modules.Machine.Abstractions.Restarting;

/// <summary>Schedules a restart of the device. One implementation per supported platform.</summary>
public interface IDeviceRestarter
{
    /// <summary>Starts a restart that happens shortly after this call returns, leaving time to report the result.</summary>
    Task ScheduleRestartAsync(CancellationToken cancellationToken);
}
