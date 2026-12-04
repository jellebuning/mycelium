using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.TimeSync.Windows.Synchronizing;
using NSubstitute;

namespace Mycelium.Worker.Modules.TimeSync.UnitTests.Windows;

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
            Arg.Is<string>(script => script.Contains("w32tm /resync /force") && script.Contains("Set-Service w32time -StartupType manual")));
        await processHandle.Received(1).WaitForExitAsync(Arg.Any<CancellationToken>());
    }
}
