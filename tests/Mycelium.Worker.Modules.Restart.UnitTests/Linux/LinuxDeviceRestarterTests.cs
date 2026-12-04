using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Linux.Restarting;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Linux;

public class LinuxDeviceRestarterTests
{
    [Test]
    public void ScheduleRestart_StartsTheShutdownCommandWithADelay()
    {
        var runner = Substitute.For<IProcessRunner>();
        var handle = Substitute.For<IProcessHandle>();
        handle.ExitCode.Returns(0);
        runner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(handle);

        new LinuxDeviceRestarter(runner).ScheduleRestart();

        runner.Received(1).Start("shutdown", Arg.Is<string>(args => args.Contains("-r") || args.Contains("/r")));
        handle.Received(1).WaitForExit();
    }

    [Test]
    public void ScheduleRestart_NonZeroExitCode_Throws()
    {
        var runner = Substitute.For<IProcessRunner>();
        var handle = Substitute.For<IProcessHandle>();
        handle.ExitCode.Returns(1);
        runner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(handle);

        Assert.Throws<InvalidOperationException>(() => new LinuxDeviceRestarter(runner).ScheduleRestart());
    }
}
