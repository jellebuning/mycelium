using System.Text;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Windows.Synchronizing;
using NSubstitute;

namespace Mycelium.Worker.Modules.Machine.UnitTests.Windows;

public class WindowsTimeSynchronizerTests
{
    [Test]
    public async Task Synchronize_StartsPowerShellWithSyncScriptAndAwaitsExit()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var processHandle = Substitute.For<IProcessHandle>();
        processHandle.WaitForExitAsync(Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(processHandle);

        var synchronizer = new WindowsTimeSynchronizer(processRunner);

        await synchronizer.SynchronizeAsync(CancellationToken.None);

        processRunner.Received(1).Start(
            "C:\\windows\\system32\\windowspowershell\\v1.0\\powershell.exe",
            Arg.Is<string>(arguments => Decode(arguments).Contains("w32tm /resync /force") && Decode(arguments).Contains("Set-Service w32time -StartupType manual")));
        await processHandle.Received(1).WaitForExitAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public void Synchronize_NonZeroExitCode_Throws()
    {
        var processRunner = Substitute.For<IProcessRunner>();
        var processHandle = Substitute.For<IProcessHandle>();
        processHandle.ExitCode.Returns(1);
        processRunner.Start(Arg.Any<string>(), Arg.Any<string>()).Returns(processHandle);

        Assert.ThrowsAsync<InvalidOperationException>(() => new WindowsTimeSynchronizer(processRunner).SynchronizeAsync(CancellationToken.None));
    }

    private static string Decode(string arguments) =>
        Encoding.Unicode.GetString(Convert.FromBase64String(arguments[(arguments.IndexOf("-EncodedCommand ", StringComparison.Ordinal) + "-EncodedCommand ".Length)..]));
}
