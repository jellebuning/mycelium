using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.SecurityScan.Abstractions.Scanning;

namespace Mycelium.Worker.Modules.SecurityScan.Windows.Scanning;

public class WinDefenderScanner : ISecurityScanner
{
    private readonly IProcessRunner _processRunner;
    private bool _isDefenderAvailable;
    private readonly string? _defenderPath;
    private readonly SemaphoreSlim _lock = new(3); //limit to 3 concurrent checks at a time

    public WinDefenderScanner(IProcessRunner processRunner)
    {
        _processRunner = processRunner;
        _defenderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "Windows Defender", "MpCmdRun.exe");
        _isDefenderAvailable = File.Exists(_defenderPath);
    }

    internal WinDefenderScanner(IProcessRunner processRunner, string? defenderPath, bool isDefenderAvailable)
    {
        _processRunner = processRunner;
        _defenderPath = defenderPath;
        _isDefenderAvailable = isDefenderAvailable;
    }

    public async Task<bool> ScanAsync(CancellationToken cancellationToken)
    {
        if (!_isDefenderAvailable) return false;
        if (_defenderPath == null) return false;
        await _lock.WaitAsync(cancellationToken);

        try
        {
            using var handle = _processRunner.Start(_defenderPath, $"-Scan -ScanType {(int)ScanType.Quick}");
            _ = Task.Run(handle.ReadToEnd, CancellationToken.None);

            await handle.WaitForExitAsync(cancellationToken)
                .WaitAsync(TimeSpan.FromMilliseconds(2500), cancellationToken);
            return handle.ExitCode == 2;
        }
        finally
        {
            _lock.Release();
        }
    }
}
