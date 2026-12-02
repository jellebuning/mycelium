using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests.Repositories;

public class OrganisationRepositoryTests
{
    private TestDatabase database = null!;
    private Guid hash;

    [SetUp]
    public async Task SetUp()
    {
        database = new TestDatabase();
        hash = Guid.NewGuid();
        await using var seed = database.CreateContext();
        var organisation = new Organisation { Hash = hash };
        organisation.Users.Add(new User { Email = "alice@example.com", Password = "hash" });
        organisation.Devices.Add(new Device { Name = "Device 1" });
        seed.Organisations.AddRange(organisation, new Organisation { Hash = Guid.NewGuid() });
        await seed.SaveChangesAsync();
    }

    [Test]
    public async Task GetByHashAsync_ReturnsTheMatchingOrganisation()
    {
        await using var context = database.CreateContext();

        var organisation = await new OrganisationRepository(context).GetByHashAsync(hash);

        Assert.That(organisation!.Hash, Is.EqualTo(hash));
    }

    [Test]
    public async Task GetByHashAsync_UnknownHash_ReturnsNull()
    {
        await using var context = database.CreateContext();

        Assert.That(await new OrganisationRepository(context).GetByHashAsync(Guid.NewGuid()), Is.Null);
    }

    [Test]
    public async Task GetAllWithUsersAndDevicesAsync_LoadsBothCollections()
    {
        await using var context = database.CreateContext();

        var organisations = await new OrganisationRepository(context).GetAllWithUsersAndDevicesAsync();

        var loaded = organisations.Single(organisation => organisation.Hash == hash);
        Assert.That(organisations, Has.Count.EqualTo(2));
        Assert.That(loaded.Users.Select(user => user.Email), Is.EqualTo(new[] { "alice@example.com" }));
        Assert.That(loaded.Devices.Select(device => device.Name), Is.EqualTo(new[] { "Device 1" }));
    }

    [Test]
    public async Task AddAsync_IsOnlyPersistedWhenTheUnitOfWorkSaves()
    {
        await using var context = database.CreateContext();
        var newHash = Guid.NewGuid();

        await new OrganisationRepository(context).AddAsync(new Organisation { Hash = newHash });
        await new UnitOfWork(context).SaveChangesAsync();

        await using var verify = database.CreateContext();
        Assert.That(await new OrganisationRepository(verify).GetByHashAsync(newHash), Is.Not.Null);
    }
}
