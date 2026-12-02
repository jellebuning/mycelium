using Mycelium.Api.Features.Devices.v1.DiskCleanup;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.DiskCleanup;

public class DiskCleanupHandlerTests
{
    private AppDbContext dbContext = null!;
    private IDeviceMessenger messenger = null!;
    private DiskCleanupHandler handler = null!;

    [SetUp]
    public void SetUp()
    {
        dbContext = TestDbContextFactory.Create();
        messenger = Substitute.For<IDeviceMessenger>();
        messenger.SendDiskCleanupRequestAsync(Arg.Any<int>(), Arg.Any<DiskCleanupMessage>(), Arg.Any<CancellationToken>())
            .Returns(true);
        handler = new DiskCleanupHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), messenger, TimeProvider.System);
    }

    [TearDown]
    public void TearDown() => dbContext.Dispose();

    [Test]
    public async Task Handle_DeviceInUsersOrganisationAndOnline_SendsDefaultMessage()
    {
        var (user, device) = await SeedAsync(DateTime.UtcNow);

        var result = await handler.Handle(new DiskCleanupCommand(device.Id, user.Id, null, null), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        await messenger.Received(1).SendDiskCleanupRequestAsync(
            device.Id,
            Arg.Is<DiskCleanupMessage>(m => m.MinimumAge == TimeSpan.FromHours(24) && m.JournalRetention == TimeSpan.FromDays(7)),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_CustomOptions_AreSentInTheMessage()
    {
        var (user, device) = await SeedAsync(DateTime.UtcNow);

        await handler.Handle(new DiskCleanupCommand(device.Id, user.Id, 48, 14), CancellationToken.None);

        await messenger.Received(1).SendDiskCleanupRequestAsync(
            device.Id,
            Arg.Is<DiskCleanupMessage>(m => m.MinimumAge == TimeSpan.FromHours(48) && m.JournalRetention == TimeSpan.FromDays(14)),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_DeviceInOtherOrganisation_ReturnsNotFoundAndSendsNothing()
    {
        var (user, _) = await SeedAsync(DateTime.UtcNow);
        var otherOrganisation = new Organisation { Hash = Guid.NewGuid() };
        dbContext.Organisations.Add(otherOrganisation);
        await dbContext.SaveChangesAsync();
        var foreignDevice = new Device { Name = "Foreign", OrganisationId = otherOrganisation.Id, LastActive = DateTime.UtcNow };
        dbContext.Devices.Add(foreignDevice);
        await dbContext.SaveChangesAsync();

        var result = await handler.Handle(new DiskCleanupCommand(foreignDevice.Id, user.Id, null, null), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
        await messenger.DidNotReceiveWithAnyArgs().SendDiskCleanupRequestAsync(default, default!, default);
    }

    [Test]
    public async Task Handle_UnknownDevice_ReturnsNotFound()
    {
        var (user, _) = await SeedAsync(DateTime.UtcNow);

        var result = await handler.Handle(new DiskCleanupCommand(9999, user.Id, null, null), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_UnknownUser_ReturnsNotFound()
    {
        var (_, device) = await SeedAsync(DateTime.UtcNow);

        var result = await handler.Handle(new DiskCleanupCommand(device.Id, 9999, null, null), CancellationToken.None);

        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_OfflineDevice_ReturnsFailedResultWithoutThrowing()
    {
        var (user, device) = await SeedAsync(DateTime.UtcNow.AddMinutes(-10));

        var result = await handler.Handle(new DiskCleanupCommand(device.Id, user.Id, null, null), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Conflict));
        await messenger.DidNotReceiveWithAnyArgs().SendDiskCleanupRequestAsync(default, default!, default);
    }

    [Test]
    public async Task Handle_NoConnectedClient_ReturnsFailedResult()
    {
        var (user, device) = await SeedAsync(DateTime.UtcNow);
        messenger.SendDiskCleanupRequestAsync(Arg.Any<int>(), Arg.Any<DiskCleanupMessage>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var result = await handler.Handle(new DiskCleanupCommand(device.Id, user.Id, null, null), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Conflict));
    }

    private async Task<(User user, Device device)> SeedAsync(DateTime lastActive)
    {
        var organisation = new Organisation { Hash = Guid.NewGuid() };
        dbContext.Organisations.Add(organisation);
        await dbContext.SaveChangesAsync();

        var user = new User { Email = "user@test.nl", Password = "x", OrganisationId = organisation.Id };
        var device = new Device { Name = "Device", OrganisationId = organisation.Id, LastActive = lastActive };
        dbContext.Users.Add(user);
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        return (user, device);
    }
}
