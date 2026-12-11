using Microsoft.EntityFrameworkCore;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Contracts.Dto.Device.Jobs;
using NUnit.Framework;
using EntityStatus = Mycelium.Api.Persistence.Entities.JobRunStatus;

namespace Mycelium.Api.IntegrationTests.Device.Worker;

public class JobResultTests
{
    private static JobRunReportDto<T> Report<T>(T result, int? runId = null)
    {
        var now = DateTime.UtcNow;
        return new JobRunReportDto<T>(runId, now.AddSeconds(-2), now, result);
    }

    [Test]
    public async Task Unauthorized_ReportRestartResult_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();

        var result = await scope.Client.PostAsync("/api/v1/devices/1/restart/result", Report(new RestartResultDto()));

        result.ShouldBeUnauthorized();
    }

    [Test]
    public async Task Device_ReportRestartResultWithoutRun_ShouldCreateASucceededRun()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/restart/result", Report(new RestartResultDto()));

        result.ShouldBeOk();
        var run = await scope.DbContext.RestartRuns.SingleAsync();
        Assert.That(run.Status, Is.EqualTo(EntityStatus.Succeeded));
        Assert.That(run.CompletedAt, Is.Not.Null);
    }

    [Test]
    public async Task Device_ReportResultForAnUnknownRun_ShouldReturnNotFound()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/security-scan/result", Report(new SecurityScanResultDto(), 12345));

        result.ShouldBeNotFound();
    }

    [Test]
    public async Task Device_ReportResultForAnotherDevice_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id + 1}/time-sync/result", Report(new TimeSyncResultDto()));

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task Device_ReportRemoteAccessResult_ShouldStoreTheConnectionId()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/remote-access/result", Report(new RemoteAccessResultDto("123456789")));

        result.ShouldBeOk();
        var run = await scope.DbContext.RemoteAccessRuns.SingleAsync();
        Assert.That(run.ConnectionId, Is.EqualTo("123456789"));
    }

    [Test]
    public async Task Device_ReportRemoteAccessResultWithoutConnectionId_ShouldReturnBadRequest()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/remote-access/result", Report(new RemoteAccessResultDto("")));

        result.ShouldBeBadRequest();
    }

    [Test]
    public async Task Device_ReportResultForAPendingRun_ShouldCompleteThatRun()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var pending = new Persistence.Entities.TimeSyncRun { DeviceId = device.Id, StartedAt = DateTime.UtcNow, Status = EntityStatus.Pending };
        scope.DbContext.TimeSyncRuns.Add(pending);
        await scope.DbContext.SaveChangesAsync();

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/time-sync/result", Report(new TimeSyncResultDto(), pending.Id));

        result.ShouldBeOk();
        var run = await scope.DbContext.TimeSyncRuns.AsNoTracking().SingleAsync();
        Assert.That(run.Status, Is.EqualTo(EntityStatus.Succeeded));
    }
}
