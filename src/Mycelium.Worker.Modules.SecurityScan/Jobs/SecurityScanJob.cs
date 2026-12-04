using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.SecurityScan.Abstractions.Scanning;

namespace Mycelium.Worker.Modules.SecurityScan.Jobs;

/// <summary>Unsupported when no implementation is registered for this OS.</summary>
public sealed class SecurityScanJob(ISecurityScanner? scanner = null) : Job<SecurityScanResultDto>
{
    public const string ModuleKey = "security-scan";

    public override string Key => ModuleKey;

    public override bool IsSupported => scanner is not null;

    protected override string ResultPath => "security-scan/result";

    protected override async Task<JobResult<SecurityScanResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        if (!await scanner!.ScanAsync(cancellationToken))
        {
            return Error.Failure("SecurityScan.Failed", "The security scan did not complete.");
        }

        return new SecurityScanResultDto();
    }
}
