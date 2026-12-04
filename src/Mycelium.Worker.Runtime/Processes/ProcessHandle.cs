using System.Diagnostics;
using Mycelium.Worker.Abstractions.Processes;

namespace Mycelium.Worker.Runtime.Processes;

internal sealed class ProcessHandle(Process process) : IProcessHandle
{
    public int ExitCode => process.ExitCode;

    public string? ReadLine() => process.StandardOutput.ReadLine();

    public string ReadToEnd() => process.StandardOutput.ReadToEnd();

    public void WaitForExit() => process.WaitForExit();

    public Task WaitForExitAsync(CancellationToken cancellationToken = default) => process.WaitForExitAsync(cancellationToken);

    public void Dispose() => process.Dispose();
}
