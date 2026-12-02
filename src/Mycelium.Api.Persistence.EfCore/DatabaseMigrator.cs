using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Abstractions;

namespace Mycelium.Api.Persistence.EfCore;

public sealed class DatabaseMigrator(AppDbContext dbContext) : IDatabaseMigrator
{
    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        if (dbContext.Database.IsRelational())
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }
    }
}
