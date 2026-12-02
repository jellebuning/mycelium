using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests.Repositories;

public class UserRepositoryTests
{
    private TestDatabase database = null!;
    private int userId;
    private int organisationId;

    [SetUp]
    public async Task SetUp()
    {
        database = new TestDatabase();
        await using var seed = database.CreateContext();
        var organisation = new Organisation { Hash = Guid.NewGuid() };
        organisation.Users.Add(new User { Email = "Alice@Example.com", Password = "hash" });
        seed.Organisations.Add(organisation);
        await seed.SaveChangesAsync();
        organisationId = organisation.Id;
        userId = organisation.Users.Single().Id;
    }

    [Test]
    public async Task GetByIdAsync_ExistingUser_ReturnsIt()
    {
        await using var context = database.CreateContext();

        var user = await new UserRepository(context).GetByIdAsync(userId);

        Assert.That(user!.Email, Is.EqualTo("Alice@Example.com"));
    }

    [Test]
    public async Task GetByIdAsync_UnknownUser_ReturnsNull()
    {
        await using var context = database.CreateContext();

        Assert.That(await new UserRepository(context).GetByIdAsync(9999), Is.Null);
    }

    [Test]
    public async Task GetByIdWithOrganisationAsync_LoadsTheOrganisation()
    {
        await using var context = database.CreateContext();

        var user = await new UserRepository(context).GetByIdWithOrganisationAsync(userId);

        Assert.That(user!.Organisation.Id, Is.EqualTo(organisationId));
    }

    [TestCase("alice@example.com")]
    [TestCase("ALICE@EXAMPLE.COM")]
    public async Task GetByEmailAsync_IsCaseInsensitive(string email)
    {
        await using var context = database.CreateContext();

        var user = await new UserRepository(context).GetByEmailAsync(email);

        Assert.That(user!.Id, Is.EqualTo(userId));
    }

    [Test]
    public async Task GetByEmailAsync_UnknownEmail_ReturnsNull()
    {
        await using var context = database.CreateContext();

        Assert.That(await new UserRepository(context).GetByEmailAsync("nobody@example.com"), Is.Null);
    }

    [Test]
    public async Task ExistsByEmailAsync_ReflectsWhetherTheEmailIsTaken()
    {
        await using var context = database.CreateContext();
        var repository = new UserRepository(context);

        Assert.That(await repository.ExistsByEmailAsync("ALICE@example.com"), Is.True);
        Assert.That(await repository.ExistsByEmailAsync("bob@example.com"), Is.False);
    }
}
