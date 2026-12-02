using Microsoft.EntityFrameworkCore;

namespace Mycelium.Api.Persistence.EfCore.UnitTests;

internal sealed class TestDatabase
{
    private readonly string name = Guid.NewGuid().ToString();

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name)
            .Options;

        return new AppDbContext(options);
    }
}
