using System.Text;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;

namespace Mycelium.Worker.Modules.Machine.Windows.Synchronizing;

public class WindowsTimeSynchronizer(IProcessRunner processRunner) : ITimeSynchronizer
{
    private const string PowerShellPath = "C:\\windows\\system32\\windowspowershell\\v1.0\\powershell.exe";

    // A failing cmdlet stops the script (ErrorActionPreference) and its message goes to the output, which is the only stream we read;
    // the native w32tm reports through its exit code, so every call is checked.
    private const string Script = """
        $ErrorActionPreference = 'Stop'
        try {
            Set-Service w32time -StartupType manual
            Start-Service -Name 'w32time'
            w32tm /config /syncfromflags:manual '/manualpeerlist:0.pool.ntp.org,0x1 1.pool.ntp.org,0x1 2.pool.ntp.org,0x1 3.pool.ntp.org,0x1' /reliable:yes
            if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
            w32tm /config /update
            if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
            w32tm /resync /force
            if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
            Set-Service w32time -StartupType disabled
        } catch {
            $_.Exception.Message
            exit 1
        }
        """;

    public async Task SynchronizeAsync(CancellationToken cancellationToken)
    {
        // PowerShell takes a script on the command line only as UTF-16 base64.
        var encodedScript = Convert.ToBase64String(Encoding.Unicode.GetBytes(Script));

        using var handle = processRunner.Start(PowerShellPath, $"-NoProfile -NonInteractive -EncodedCommand {encodedScript}");
        var output = handle.ReadToEndAsync(cancellationToken);
        await handle.WaitForExitAsync(cancellationToken);
        var text = (await output).Trim();

        if (handle.ExitCode != 0)
        {
            throw new InvalidOperationException($"Synchronising the time failed with exit code {handle.ExitCode}: {text}");
        }
    }
}
