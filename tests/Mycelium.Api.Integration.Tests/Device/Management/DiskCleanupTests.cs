using System.Net;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.IntegrationTests.Common;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using NUnit.Framework;
using DeviceEntity = Mycelium.Api.Persistence.Entities.Device;

namespace Mycelium.Api.IntegrationTests.Device.Management;

public class DiskCleanupTests
{
    [Test]
    public async Task AuthorizedDevice_ReportDiskCleanupResult_ShouldStoreRun()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var started = DateTime.UtcNow;
        var payload = new JobRunReportDto<DiskCleanupResultDto>(null, started, started.AddSeconds(5), new DiskCleanupResultDto([new DiskCleanupTargetDto("/tmp", 2048, 4, 1, [])]));

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id}/disk-cleanup/result", payload);

        result.ShouldBeOk();
        var run = await scope.DbContext.DiskCleanupRuns.Include(r => r.Targets).SingleAsync();
        Assert.That(run.DeviceId, Is.EqualTo(device.Id));
        Assert.That(run.BytesFreed, Is.EqualTo(2048));
        Assert.That(run.Targets, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task AuthorizedDevice_ReportDiskCleanupResultForAnotherDevice_ShouldReturnForbidden()
    {
        await using var scope = new TestScope();
        await scope.AuthenticateAsDeviceAsync();
        var device = scope.DbContext.Devices.Single();
        var payload = new JobRunReportDto<DiskCleanupResultDto>(null, DateTime.UtcNow, DateTime.UtcNow, new DiskCleanupResultDto([]));

        var result = await scope.Client.PostAsync($"/api/v1/devices/{device.Id + 1}/disk-cleanup/result", payload);

        result.ShouldBeForbidden();
    }

    [Test]
    public async Task Unauthorized_ReportDiskCleanupResult_ShouldReturnUnauthorized()
    {
        await using var scope = new TestScope();
        var payload = new JobRunReportDto<DiskCleanupResultDto>(null, DateTime.UtcNow, DateTime.UtcNow, new DiskCleanupResultDto([]));

        var result = await scope.Client.PostAsync("/api/v1/devices/1/disk-cleanup/result", payload);

        result.ShouldBeUnauthorized();
    }
}
