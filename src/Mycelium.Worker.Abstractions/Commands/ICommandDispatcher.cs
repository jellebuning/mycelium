namespace Mycelium.Worker.Abstractions.Commands;

/// <summary>Entry point for command-triggered runs (the RunJobMessage sent by the API).</summary>
public interface ICommandDispatcher
{
    Task RunCommandAsync(int runId, string jobKey, CancellationToken cancellationToken);
}
