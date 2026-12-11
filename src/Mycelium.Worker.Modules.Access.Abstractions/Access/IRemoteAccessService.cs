namespace Mycelium.Worker.Modules.Access.Abstractions.Access;

/// <summary>Starts a remote access session with a remote control tool. One implementation per tool (currently AnyDesk, Windows only).</summary>
public interface IRemoteAccessService
{
    bool IsRunning { get; }

    Task<ConnectionDetails> StartAsync(CancellationToken cancellationToken);

    Task StopAsync(CancellationToken cancellationToken);
}
