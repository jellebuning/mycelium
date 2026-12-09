using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Restarting;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Restarting;

public class ProcessDeviceRestarterTests
{
    private static (IProcessRunner Runner, IProcessHandle Handle) Create(int exitCode)
    {
        var runner = Substitute.For<IProcessRunner>();
        var handle = Substitute.For<IProcessHandle>();
        handle.ExitCode.Returns(exitCode);
        runner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(handle);
        return (runner, handle);
    }

    [Test]
    public async Task ScheduleRestart_StartsTheGivenCommandAndWaitsForIt()
    {
        var (runner, handle) = Create(exitCode: 0);

        await new ProcessDeviceRestarter(runner, "shutdown", "-r +1").ScheduleRestartAsync(CancellationToken.None);

        runner.Received(1).Start("shutdown", "-r +1");
        await handle.Received(1).WaitForExitAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public void ScheduleRestart_NonZeroExitCode_Throws()
    {
        var (runner, _) = Create(exitCode: 1);

        Assert.ThrowsAsync<InvalidOperationException>(() => new ProcessDeviceRestarter(runner, "shutdown", "-r +1").ScheduleRestartAsync(CancellationToken.None));
    }
}
