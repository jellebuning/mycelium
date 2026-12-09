using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;

namespace Mycelium.Worker.Modules.Security.Windows.Scanning;

public sealed class WinDefenderScanner : ISecurityScanner
{
    private readonly IProcessRunner _processRunner;
    private readonly string _defenderPath;
    private readonly bool _isDefenderAvailable;

    public WinDefenderScanner(IProcessRunner processRunner)
        : this(processRunner, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Windows Defender", "MpCmdRun.exe"))
    {
    }

    private WinDefenderScanner(IProcessRunner processRunner, string defenderPath)
        : this(processRunner, defenderPath, File.Exists(defenderPath))
    {
    }

    internal WinDefenderScanner(IProcessRunner processRunner, string defenderPath, bool isDefenderAvailable)
    {
        _processRunner = processRunner;
        _defenderPath = defenderPath;
        _isDefenderAvailable = isDefenderAvailable;
    }

    public async Task<bool> ScanAsync(CancellationToken cancellationToken)
    {
        if (!_isDefenderAvailable)
        {
            return false;
        }

        using var handle = _processRunner.Start(_defenderPath, $"-Scan -ScanType {(int)ScanType.Quick}");
        var output = handle.ReadToEndAsync(cancellationToken);

        await handle.WaitForExitAsync(cancellationToken)
            .WaitAsync(TimeSpan.FromMilliseconds(2500), cancellationToken);
        await output;
        return handle.ExitCode == 2;
    }
}
