using System.Diagnostics;
using Mycelium.Worker.Abstractions.Processes;

namespace Mycelium.Worker.Runtime.Processes;

public sealed class ProcessRunner : IProcessRunner
{
    public IProcessHandle Start(string fileName, string arguments)
    {
        var process = Process.Start(new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        }) ?? throw new InvalidOperationException($"Could not start {fileName}.");

        return new ProcessHandle(process);
    }
}
