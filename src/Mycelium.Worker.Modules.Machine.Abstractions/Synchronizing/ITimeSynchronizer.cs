namespace Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;

/// <summary>Synchronises the device clock with a time source. Only Windows has an implementation.</summary>
public interface ITimeSynchronizer
{
    Task SynchronizeAsync(CancellationToken cancellationToken);
}
