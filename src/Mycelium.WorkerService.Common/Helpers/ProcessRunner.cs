namespace Mycelium.WorkerService.Common.Helpers;

public sealed class ProcessRunner : IProcessRunner
{
    public IProcessHandle Start(string fileName, string arguments)
    {
        return new ProcessHandle(ProcessHelper.Start(fileName, arguments));
    }
}
