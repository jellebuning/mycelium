namespace Mycelium.Worker.Abstractions.Commands;

/// <summary>Entry point for command-triggered runs (the RunJobMessage sent by the API, or the runs it still holds for this device).</summary>
public interface ICommandDispatcher
{
    /// <summary>Starts the run, unless it was claimed before.</summary>
    Task RunCommandAsync(int runId, string jobKey, CancellationToken cancellationToken);

    /// <summary>Starts the runs the API created for this device that no worker claimed, e.g. a command lost with the connection.</summary>
    Task RunPendingAsync(CancellationToken cancellationToken);
}
