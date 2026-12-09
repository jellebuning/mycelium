namespace Mycelium.Worker.Abstractions.Processes;

public interface IProcessHandle : IDisposable
{
    int ExitCode { get; }
    Task<string?> ReadLineAsync(CancellationToken cancellationToken = default);
    Task<string> ReadToEndAsync(CancellationToken cancellationToken = default);
    Task WaitForExitAsync(CancellationToken cancellationToken = default);
}
