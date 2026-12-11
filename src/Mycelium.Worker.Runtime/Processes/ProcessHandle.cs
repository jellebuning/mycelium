using System.Diagnostics;
using Mycelium.Worker.Abstractions.Processes;

namespace Mycelium.Worker.Runtime.Processes;

internal sealed class ProcessHandle(Process process) : IProcessHandle
{
    public int ExitCode => process.ExitCode;

    public async Task<string?> ReadLineAsync(CancellationToken cancellationToken = default) => await process.StandardOutput.ReadLineAsync(cancellationToken);

    public Task<string> ReadToEndAsync(CancellationToken cancellationToken = default) => process.StandardOutput.ReadToEndAsync(cancellationToken);

    public Task WaitForExitAsync(CancellationToken cancellationToken = default) => process.WaitForExitAsync(cancellationToken);

    public void Dispose() => process.Dispose();
}
