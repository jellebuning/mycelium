using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests;

internal sealed class MigratedDatabase : IAsyncDisposable
{
    private readonly string connectionString;

    private MigratedDatabase(string connectionString) => this.connectionString = connectionString;

    /// <summary>Creates a database migrated to <paramref name="targetMigration"/>, or to the latest migration.</summary>
    public static async Task<MigratedDatabase> CreateAsync(string? targetMigration = null)
    {
        var builder = new SqlConnectionStringBuilder(SqlServerContainerFixture.ConnectionString)
        {
            InitialCatalog = $"mycelium_{Guid.NewGuid():N}"
        };

        var database = new MigratedDatabase(builder.ConnectionString);
        await using var context = database.CreateContext();
        await context.GetService<IMigrator>().MigrateAsync(targetMigration);

        return database;
    }

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AppDbContext(options);
    }

    public async ValueTask DisposeAsync()
    {
        await using var context = CreateContext();
        await context.Database.EnsureDeletedAsync();
    }
}
