using Mycelium.Worker.Abstractions.Jobs;

namespace Mycelium.Worker.Runtime.UnitTests.TestSupport;

internal sealed class TestJob(JobResult<TestResult> result) : Job<TestResult>
{
    public override string Key => "test";

    public override bool IsSupported => true;

    protected override string ResultPath => "test/result";

    protected override Task<JobResult<TestResult>> RunAsync(JobContext context, CancellationToken cancellationToken) =>
        Task.FromResult(result);
}
