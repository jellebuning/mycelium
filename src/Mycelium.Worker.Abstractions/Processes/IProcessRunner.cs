namespace Mycelium.Worker.Abstractions.Processes;

public interface IProcessRunner
{
    IProcessHandle Start(string fileName, string arguments);
}
