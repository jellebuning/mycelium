using Mycelium.Worker.Abstractions.Api;
using Mycelium.Worker.Abstractions.Jobs;

namespace Mycelium.Worker.Runtime.UnitTests.TestSupport;

internal sealed class TestJob(JobResult<TestResult> result, IDeviceApiClient api, TimeProvider clock) : Job<TestResult>(api, clock)
{
    public override string Key => "test";

    protected override string ResultPath => "test/result";

    protected override Task<JobResult<TestResult>> RunAsync(JobContext context, CancellationToken cancellationToken) =>
        Task.FromResult(result);
}
