using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests;

public class OrganisationFilterTests
{
    private TestDatabase database = null!;

    [SetUp]
    public async Task SetUp()
    {
        database = new TestDatabase();
        await using var context = database.CreateContext();
        context.Devices.AddRange(
            new Device { OrganisationId = 1, Name = "A" },
            new Device { OrganisationId = 2, Name = "B" });
        context.Users.AddRange(
            new User { OrganisationId = 1, Email = "a@example.com", Password = "x" },
            new User { OrganisationId = 2, Email = "b@example.com", Password = "x" });
        await context.SaveChangesAsync();
    }

    [Test]
    public async Task WithOrganisationClaim_OnlyOwnDevicesAndUsersAreVisible()
    {
        await using var context = database.CreateContext(organisationId: 1);

        Assert.That(await context.Devices.Select(device => device.Name).ToListAsync(), Is.EqualTo(new[] { "A" }));
        Assert.That(await context.Users.Select(user => user.Email).ToListAsync(), Is.EqualTo(new[] { "a@example.com" }));
    }

    [Test]
    public async Task WithoutOrganisationClaim_EverythingIsVisible()
    {
        await using var context = database.CreateContext();

        Assert.That(await context.Devices.CountAsync(), Is.EqualTo(2));
        Assert.That(await context.Users.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task WithOrganisationClaim_OnlyOwnOrganisationIsVisible()
    {
        var other = new TestDatabase();
        int ownId;
        await using (var all = other.CreateContext())
        {
            all.Organisations.AddRange(new Organisation { Hash = Guid.NewGuid() }, new Organisation { Hash = Guid.NewGuid() });
            await all.SaveChangesAsync();
            ownId = (await all.Organisations.OrderBy(organisation => organisation.Id).FirstAsync()).Id;

            Assert.That(await all.Organisations.CountAsync(), Is.EqualTo(2));
        }

        await using var scoped = other.CreateContext(ownId);

        Assert.That(await scoped.Organisations.Select(organisation => organisation.Id).ToListAsync(), Is.EqualTo(new[] { ownId }));
    }
}
