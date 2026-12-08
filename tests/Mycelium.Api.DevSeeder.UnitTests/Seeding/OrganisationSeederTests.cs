using Mycelium.Api.DevSeeder.Seeding;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.DevSeeder.UnitTests.Seeding;

public class OrganisationSeederTests
{
    private static readonly Guid Hash = Guid.Parse("3e9511b0-ed4f-43e5-b34f-782a50186c99");

    private IOrganisationRepository organisations = null!;
    private IUnitOfWork unitOfWork = null!;
    private OrganisationSeeder seeder = null!;

    [SetUp]
    public void SetUp()
    {
        organisations = Substitute.For<IOrganisationRepository>();
        unitOfWork = Substitute.For<IUnitOfWork>();
        seeder = new OrganisationSeeder(organisations, unitOfWork);
    }

    [Test]
    public async Task Seed_WhenTheOrganisationIsMissing_CreatesItWithTheHashAndSaves()
    {
        organisations.GetByHashAsync(Hash, Arg.Any<CancellationToken>()).Returns((Organisation?)null);

        var created = await seeder.SeedAsync(Hash);

        Assert.That(created, Is.True);
        await organisations.Received(1).AddAsync(Arg.Is<Organisation>(organisation => organisation.Hash == Hash), Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Seed_WhenTheOrganisationExists_ChangesNothing()
    {
        organisations.GetByHashAsync(Hash, Arg.Any<CancellationToken>()).Returns(new Organisation { Hash = Hash });

        var created = await seeder.SeedAsync(Hash);

        Assert.That(created, Is.False);
        await organisations.DidNotReceive().AddAsync(Arg.Any<Organisation>(), Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
