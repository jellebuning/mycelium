using Microsoft.EntityFrameworkCore;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Device.Worker;

public class PendingRunTests
{
    private static async Task<(TestScope Scope, int DeviceId)> DeviceScopeAsync()
    {
        var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        return (scope, scope.DbContext.Devices.Single().Id);
    }

    private static async Task<int> AddRunAsync(TestScope scope, int deviceId, JobRunStatus status, TimeSpan age)
    {
        var run = new TimeSyncRun { DeviceId = deviceId, Status = status, StartedAt = DateTime.UtcNow - age };
        scope.DbContext.TimeSyncRuns.Add(run);
        await scope.DbContext.SaveChangesAsync();
        return run.Id;
    }

    [Test]
    public async Task Unauthorized_GetPendingRuns_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();

        var result = await scope.Client.GetAsync("/api/v1/devices/1/jobs/pending");

        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task Device_GetPendingRuns_ShouldReturnItsRecentPendingRunsOnly()
    {
        var (scope, deviceId) = await DeviceScopeAsync();
        await using var _ = scope;
        var recent = await AddRunAsync(scope, deviceId, JobRunStatus.Pending, TimeSpan.FromSeconds(30));
        await AddRunAsync(scope, deviceId, JobRunStatus.Pending, TimeSpan.FromHours(1));
        await AddRunAsync(scope, deviceId, JobRunStatus.Running, TimeSpan.FromSeconds(30));

        var result = await scope.Client.GetAsync($"/api/v1/devices/{deviceId}/jobs/pending");

        result.ShouldBeOk();
        var pending = await result.Content.DeserializeAsync<List<RunJobMessage>>();
        Assert.That(pending, Is.EqualTo(new[] { new RunJobMessage(recent, "time-sync") }));
    }

    [Test]
    public async Task Device_GetPendingRunsOfAnotherDevice_ShouldReturnForbidden()
    {
        var (scope, deviceId) = await DeviceScopeAsync();
        await using var _ = scope;

        var result = await scope.Client.GetAsync($"/api/v1/devices/{deviceId + 1}/jobs/pending");

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task Device_ClaimPendingRun_ShouldStartItOnce()
    {
        var (scope, deviceId) = await DeviceScopeAsync();
        await using var _ = scope;
        var runId = await AddRunAsync(scope, deviceId, JobRunStatus.Pending, TimeSpan.FromSeconds(5));
        var uri = $"/api/v1/devices/{deviceId}/jobs/time-sync/runs/{runId}/claim";

        var first = await scope.Client.PostAsync(uri, content: null);
        var second = await scope.Client.PostAsync(uri, content: null);

        first.ShouldBeOk();
        Assert.That(second.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Conflict));
        Assert.That((await scope.DbContext.TimeSyncRuns.AsNoTracking().SingleAsync()).Status, Is.EqualTo(JobRunStatus.Running));
    }

    [Test]
    public async Task Device_ClaimUnknownRun_ShouldReturnNotFound()
    {
        var (scope, deviceId) = await DeviceScopeAsync();
        await using var _ = scope;

        var result = await scope.Client.PostAsync($"/api/v1/devices/{deviceId}/jobs/time-sync/runs/999/claim", content: null);

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task Device_ClaimRunOfAnotherDevice_ShouldReturnForbidden()
    {
        var (scope, deviceId) = await DeviceScopeAsync();
        await using var _ = scope;

        var result = await scope.Client.PostAsync($"/api/v1/devices/{deviceId + 1}/jobs/time-sync/runs/1/claim", content: null);

        result.ShouldBeForbidden();
    }
}
