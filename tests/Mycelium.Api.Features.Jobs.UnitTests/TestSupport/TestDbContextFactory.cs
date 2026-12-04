using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.EfCore;

namespace Mycelium.Api.Features.Jobs.UnitTests.TestSupport;

internal static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options, new HttpContextAccessor { HttpContext = new DefaultHttpContext() });
    }
}
