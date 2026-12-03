using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests;

public class MigrationTests
{
    [Test]
    public async Task Migrations_ApplyToAnEmptyDatabase_AndLeaveNothingPending()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        Assert.That(await context.Database.GetPendingMigrationsAsync(), Is.Empty);
        Assert.That(await context.Database.GetAppliedMigrationsAsync(), Is.Not.Empty);
    }

    [Test]
    public async Task TheModel_MatchesTheMigrations()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        Assert.That(context.Database.HasPendingModelChanges(), Is.False, "Add a migration for the model changes.");
    }

    [Test]
    public async Task TheMigratorAbstraction_AppliesMigrationsToAnEmptyDatabase()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        await new DatabaseMigrator(context).MigrateAsync();

        Assert.That(await context.Database.GetPendingMigrationsAsync(), Is.Empty);
    }

    [Test]
    public async Task Migrations_CanBeAppliedTwiceWithoutError()
    {
        await using var database = await MigratedDatabase.CreateAsync();
        await using var context = database.CreateContext();

        await Assert.DoesNotThrowAsync(() => context.Database.MigrateAsync());
    }
}
