using System.Net;
using System.Text.Json;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Testing;

namespace Mycelium.Worker.Runtime.UnitTests.Api;

public class JobRunsApiTests
{
    [Test]
    public async Task ReportFailureAsync_PostsTheEnvelopeToTheJobFailureEndpoint()
    {
        var handler = FakeHttpMessageHandler.Json("{}");

        await new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity(4))
            .ReportFailureAsync("disk-cleanup", new JobRunEnvelopeDto(3, JobRunStatus.TimedOut, DateTime.UtcNow, DateTime.UtcNow, "boom"), CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/4/jobs/disk-cleanup/failure"));
        Assert.That(request.Body, Does.Contain("\"status\":\"TimedOut\"").And.Contain("\"runId\":3").And.Contain("\"error\":\"boom\""));
    }

    [Test]
    public async Task ReportResultAsync_PostsTheRuntimeTypeOfTheResultToTheKeyResultEndpoint()
    {
        var handler = FakeHttpMessageHandler.Json("{}");
        var result = new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", 100, 2, 1, ["warning"])]);
        var started = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        await new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity(4))
            .ReportResultAsync("disk-cleanup", new JobRunReportDto<object>(9, started, started.AddSeconds(5), result), CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(request.Path, Is.EqualTo("/api/v1/devices/4/disk-cleanup/result"));
        var body = JsonSerializer.Deserialize<JobRunReportDto<DiskCleanupResultDto>>(request.Body, JsonSerializerOptions.Web)!;
        Assert.That(body.RunId, Is.EqualTo(9));
        Assert.That(body.Result.Targets.Single().Errors, Is.EqualTo(new[] { "warning" }));
    }

    [Test]
    public async Task GetPendingAsync_ReadsThePendingRunsOfTheDevice()
    {
        var handler = FakeHttpMessageHandler.Json("""[{"runId":3,"jobKey":"restart"},{"runId":8,"jobKey":"time-sync"}]""");

        var pending = await new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity(4)).GetPendingAsync(CancellationToken.None);

        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/4/jobs/pending"));
        Assert.That(pending, Is.EqualTo(new[] { new RunJobMessage(3, "restart"), new RunJobMessage(8, "time-sync") }));
    }

    [Test]
    public async Task ClaimAsync_PostsToTheClaimEndpointAndReturnsTrueWhenTheRunIsClaimed()
    {
        var handler = FakeHttpMessageHandler.Json("""{"runId":7,"jobKey":"disk-cleanup"}""");

        var claimed = await new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity(4)).ClaimAsync("disk-cleanup", 7, CancellationToken.None);

        Assert.That(claimed, Is.True);
        Assert.That(handler.Requests.Single().Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(handler.Requests.Single().Path, Is.EqualTo("/api/v1/devices/4/jobs/disk-cleanup/runs/7/claim"));
    }

    [Test]
    public async Task ClaimAsync_RunClaimedBefore_ReturnsFalse()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);

        Assert.That(await new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity()).ClaimAsync("restart", 1, CancellationToken.None), Is.False);
    }

    [TestCase(HttpStatusCode.NotFound)]
    [TestCase(HttpStatusCode.InternalServerError)]
    public void ClaimAsync_OtherErrors_Throw(HttpStatusCode status)
    {
        var handler = FakeHttpMessageHandler.Json("{}", status);
        var api = new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity());

        Assert.ThrowsAsync<HttpRequestException>(() => api.ClaimAsync("restart", 1, CancellationToken.None));
    }

    [Test]
    public void ReportFailureAsync_ErrorResponse_Throws()
    {
        var handler = FakeHttpMessageHandler.Json("{}", HttpStatusCode.Conflict);
        var api = new JobRunsApi(handler.CreateDeviceClient(), TestDevice.Identity());

        Assert.ThrowsAsync<HttpRequestException>(() => api.ReportFailureAsync("restart", new JobRunEnvelopeDto(null, JobRunStatus.Failed, DateTime.UtcNow, DateTime.UtcNow, null), CancellationToken.None));
    }
}
