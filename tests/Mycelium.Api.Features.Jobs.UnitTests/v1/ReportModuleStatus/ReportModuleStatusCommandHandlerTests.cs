using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mycelium.Api.Features.Jobs.v1.ReportModuleStatus;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ReportModuleStatus;

public class ReportModuleStatusCommandHandlerTests
{
    private static readonly DateTime Now = new(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);

    private static ReportModuleStatusCommandHandler CreateHandler(AppDbContext dbContext) =>
        new(new DeviceRepository(dbContext), new ModuleStatusRepository(dbContext), new UnitOfWork(dbContext));

    [Test]
    public async Task Handle_FirstReport_CreatesTheStatus()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);

        var result = await CreateHandler(dbContext).Handle(
            new ReportModuleStatusCommand(device.Id, "disk", new ModuleStatusDto("disk", true, Now, null, null)),
            CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        var status = await dbContext.ModuleStatuses.SingleAsync();
        Assert.That(status.Supported, Is.True);
        Assert.That(status.LastSuccessAt, Is.EqualTo(Now));
    }

    [Test]
    public async Task Handle_ErrorReport_KeepsTheLastSuccess()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);
        var handler = CreateHandler(dbContext);
        await handler.Handle(new ReportModuleStatusCommand(device.Id, "disk", new ModuleStatusDto("disk", true, Now, null, null)), CancellationToken.None);

        await handler.Handle(new ReportModuleStatusCommand(device.Id, "disk", new ModuleStatusDto("disk", true, null, Now.AddMinutes(1), "no access")), CancellationToken.None);

        var status = await dbContext.ModuleStatuses.SingleAsync();
        Assert.That(status.LastSuccessAt, Is.EqualTo(Now));
        Assert.That(status.LastErrorAt, Is.EqualTo(Now.AddMinutes(1)));
        Assert.That(status.LastError, Is.EqualTo("no access"));
    }

    [Test]
    public async Task Handle_UnsupportedReport_MarksTheModuleUnsupported()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var device = await TestDevices.AddAsync(dbContext, Now);

        await CreateHandler(dbContext).Handle(new ReportModuleStatusCommand(device.Id, "software", new ModuleStatusDto("software", false, null, null, null)), CancellationToken.None);

        Assert.That((await dbContext.ModuleStatuses.SingleAsync()).Supported, Is.False);
    }

    [Test]
    public async Task Handle_ReportsAreKeptPerDeviceAndModule()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var first = await TestDevices.AddAsync(dbContext, Now);
        var second = await TestDevices.AddAsync(dbContext, Now);
        var handler = CreateHandler(dbContext);

        await handler.Handle(new ReportModuleStatusCommand(first.Id, "disk", new ModuleStatusDto("disk", true, Now, null, null)), CancellationToken.None);
        await handler.Handle(new ReportModuleStatusCommand(second.Id, "disk", new ModuleStatusDto("disk", true, Now, null, null)), CancellationToken.None);
        await handler.Handle(new ReportModuleStatusCommand(first.Id, "software", new ModuleStatusDto("software", true, Now, null, null)), CancellationToken.None);

        Assert.That(await dbContext.ModuleStatuses.CountAsync(), Is.EqualTo(3));
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();

        var result = await CreateHandler(dbContext).Handle(
            new ReportModuleStatusCommand(5, "disk", new ModuleStatusDto("disk", true, Now, null, null)),
            CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }
}
