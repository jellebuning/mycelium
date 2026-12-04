using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;

namespace Mycelium.Worker.Modules.Security.Jobs;

public sealed class SecurityScanJob(ISecurityScanner scanner, IDeviceApiClient api, TimeProvider clock) : Job<SecurityScanResultDto>(api, clock)
{
    public const string ModuleKey = "security-scan";

    public override string Key => ModuleKey;

    protected override string ResultPath => "security-scan/result";

    protected override async Task<JobResult<SecurityScanResultDto>> RunAsync(JobContext context, CancellationToken cancellationToken)
    {
        if (!await scanner.ScanAsync(cancellationToken))
        {
            return Error.Failure("SecurityScan.Failed", "The security scan did not complete.");
        }

        return new SecurityScanResultDto();
    }
}
