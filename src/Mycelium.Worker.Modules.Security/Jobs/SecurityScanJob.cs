using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;

namespace Mycelium.Worker.Modules.Security.Jobs;

public sealed class SecurityScanJob(ISecurityScanner scanner) : Job<SecurityScanResultDto>
{
    public override string Key => "security-scan";

    public override async Task<SecurityScanResultDto> RunAsync(CancellationToken cancellationToken)
    {
        if (!await scanner.ScanAsync(cancellationToken))
        {
            throw new InvalidOperationException("The security scan did not complete.");
        }

        return new SecurityScanResultDto();
    }
}
