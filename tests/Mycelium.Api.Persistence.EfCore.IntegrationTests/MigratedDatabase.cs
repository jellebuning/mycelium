using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests;

internal sealed class MigratedDatabase : IAsyncDisposable
{
    private readonly string connectionString;

    private MigratedDatabase(string connectionString) => this.connectionString = connectionString;

    public static async Task<MigratedDatabase> CreateAsync()
    {
        var builder = new SqlConnectionStringBuilder(SqlServerContainerFixture.ConnectionString)
        {
            InitialCatalog = $"mycelium_{Guid.NewGuid():N}"
        };

        var database = new MigratedDatabase(builder.ConnectionString);
        await using var context = database.CreateContext();
        await context.Database.MigrateAsync();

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
