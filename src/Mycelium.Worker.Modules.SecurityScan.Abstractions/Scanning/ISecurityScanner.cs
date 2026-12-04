namespace Mycelium.Worker.Modules.SecurityScan.Abstractions.Scanning;

/// <summary>Runs a security scan on the device. Only Windows has an implementation.</summary>
public interface ISecurityScanner
{
    /// <summary>True when the scan completed, false when it could not run.</summary>
    Task<bool> ScanAsync(CancellationToken cancellationToken);
}
