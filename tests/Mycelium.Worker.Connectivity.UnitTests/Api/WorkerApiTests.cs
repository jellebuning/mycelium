using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.UnitTests.TestSupport;

namespace Mycelium.Worker.Connectivity.UnitTests.Api;

public class WorkerApiTests
{
    private static WorkerApi Create(TestSession session, FakeHttpMessageHandler handler) =>
        new(new DeviceApiClient(new HttpClient(handler) { BaseAddress = session.Options.ApiBaseAddress }, session.Session));

    [Test]
    public async Task GetDefinitions_ReturnsAnEmptyListForAnEmptyBody()
    {
        using var session = await TestSession.RegisteredAsync(4);
        var handler = FakeHttpMessageHandler.Json("null");

        var definitions = await Create(session, handler).GetDefinitionsAsync(CancellationToken.None);

        Assert.That(definitions, Is.Empty);
        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/4/jobs"));
    }

    [Test]
    public async Task ReportModuleStatus_PutsToTheModuleStatusEndpoint()
    {
        using var session = await TestSession.RegisteredAsync(4);
        var handler = FakeHttpMessageHandler.Json("{}");

        await Create(session, handler).ReportModuleStatusAsync(new ModuleStatusDto("software", false, null, null, null), CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/4/modules/software/status"));
        Assert.That(request.Body, Does.Contain("\"supported\":false"));
    }

    [Test]
    public async Task ReportRunFailure_PostsTheEnvelopeToTheJobFailureEndpoint()
    {
        using var session = await TestSession.RegisteredAsync(4);
        var handler = FakeHttpMessageHandler.Json("{}");

        await Create(session, handler).ReportRunFailureAsync("disk-cleanup", new JobRunEnvelopeDto(null, JobRunStatus.Failed, DateTime.UtcNow, DateTime.UtcNow, "boom"), CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/4/jobs/disk-cleanup/failure"));
        Assert.That(request.Body, Does.Contain("\"error\":\"boom\""));
    }
}
