namespace Mycelium.WorkerService.Common.Helpers;

public interface IProcessRunner
{
    IProcessHandle Start(string fileName, string arguments);
}
