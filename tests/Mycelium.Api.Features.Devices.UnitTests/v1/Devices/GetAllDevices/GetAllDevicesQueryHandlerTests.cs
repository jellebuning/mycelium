using Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Devices.GetAllDevices;

public class GetAllDevicesQueryHandlerTests
{
    [Test]
    public async Task Handle_UserNotFound_ReturnsNotFound()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using var dbContext = TestDbContextFactory.Create(databaseName, organisationId: null);
        var handler = new GetAllDevicesQueryHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), TimeProvider.System);

        var result = await handler.Handle(new GetAllDevicesQuery(1), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_UserFound_ReturnsOnlyOrganisationDevicesWithActiveCount()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using var dbContext = TestDbContextFactory.Create(databaseName, organisationId: null);
        var organisation = new Organisation { Hash = Guid.NewGuid() };
        var otherOrganisation = new Organisation { Hash = Guid.NewGuid() };
        var user = new User { Email = "a@b.com", Password = "hash", Organisation = organisation, OrganisationId = 0 };
        organisation.Users.Add(user);

        var activeDevice = new Device { Name = "Active", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow };
        var inactiveDevice = new Device { Name = "Inactive", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow.AddMinutes(-10) };
        organisation.Devices.Add(activeDevice);
        organisation.Devices.Add(inactiveDevice);
        otherOrganisation.Devices.Add(new Device { Name = "OtherOrgDevice", CreatedOn = DateTime.UtcNow, LastActive = DateTime.UtcNow });

        dbContext.Organisations.AddRange(organisation, otherOrganisation);
        await dbContext.SaveChangesAsync();

        await using var callerContext = TestDbContextFactory.Create(databaseName, organisation.Id);
        var handler = new GetAllDevicesQueryHandler(new UserRepository(callerContext), new DeviceRepository(callerContext), TimeProvider.System);
        var result = await handler.Handle(new GetAllDevicesQuery(user.Id), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().TotalDevices, Is.EqualTo(2));
        Assert.That(result.GetSuccessValue().ActiveDevices, Is.EqualTo(1));
        Assert.That(result.GetSuccessValue().OrganisationHash, Is.EqualTo(organisation.Hash));
        Assert.That(result.GetSuccessValue().Devices.Select(d => d.Name), Is.EquivalentTo(["Active", "Inactive"]));
    }
}
