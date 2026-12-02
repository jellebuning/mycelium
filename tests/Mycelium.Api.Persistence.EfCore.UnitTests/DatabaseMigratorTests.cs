using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests;

public class DatabaseMigratorTests
{
    [Test]
    public void MigrateAsync_NonRelationalProvider_DoesNothingAndDoesNotThrow()
    {
        using var context = new TestDatabase().CreateContext();

        Assert.DoesNotThrowAsync(() => new DatabaseMigrator(context).MigrateAsync());
    }
}
