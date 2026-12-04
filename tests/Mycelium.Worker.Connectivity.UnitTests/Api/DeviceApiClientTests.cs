using System.Net;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Connectivity.Api;
using Mycelium.Worker.Connectivity.UnitTests.TestSupport;

namespace Mycelium.Worker.Connectivity.UnitTests.Api;

public class DeviceApiClientTests
{
    private static DeviceApiClient Create(TestSession session, FakeHttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = session.Options.ApiBaseAddress }, session.Session);

    [Test]
    public async Task GetAsync_ReadsTheApisStringEnumsAndCamelCase()
    {
        using var session = await TestSession.RegisteredAsync(7);
        var handler = FakeHttpMessageHandler.Json("""[{"key":"disk","kind":"Collector","triggers":"OnStartup, Scheduled","cron":"*/10 * * * *","timeoutSeconds":60,"enabled":true}]""");

        var definitions = await Create(session, handler).GetAsync<List<JobDefinitionDto>>("jobs", CancellationToken.None);

        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/7/jobs"));
        var disk = definitions!.Single();
        Assert.That(disk.Kind, Is.EqualTo(JobKind.Collector));
        Assert.That(disk.Triggers, Is.EqualTo(JobTriggerType.OnStartup | JobTriggerType.Scheduled));
        Assert.That(disk.Cron, Is.EqualTo("*/10 * * * *"));
        Assert.That(disk.TimeoutSeconds, Is.EqualTo(60));
    }

    [Test]
    public async Task PostAsync_SendsCamelCaseJsonWithStringEnumsToTheDeviceUrl()
    {
        using var session = await TestSession.RegisteredAsync(7);
        var handler = FakeHttpMessageHandler.Json("{}");
        var envelope = new JobRunEnvelopeDto(3, JobRunStatus.TimedOut, DateTime.UtcNow, DateTime.UtcNow, "slow");

        await Create(session, handler).PostAsync("jobs/restart/failure", envelope, CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/7/jobs/restart/failure"));
        Assert.That(request.Body, Does.Contain("\"status\":\"TimedOut\"").And.Contain("\"runId\":3"));
    }

    [Test]
    public async Task PutAsync_UsesPut()
    {
        using var session = await TestSession.RegisteredAsync(7);
        var handler = FakeHttpMessageHandler.Json("{}");

        await Create(session, handler).PutAsync("disks", new[] { 1 }, CancellationToken.None);

        Assert.That(handler.Requests.Single().Method, Is.EqualTo(HttpMethod.Put));
        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/7/disks"));
    }

    [Test]
    public async Task PostAsync_ErrorResponse_Throws()
    {
        using var session = await TestSession.RegisteredAsync();
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);

        await Assert.ThrowsAsync<HttpRequestException>(() => Create(session, handler).PostAsync("ping", new { }, CancellationToken.None));
    }
}
