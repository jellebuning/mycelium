using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Mycelium.Api.Persistence.EfCore.UnitTests;

internal sealed class TestDatabase
{
    private readonly string name = Guid.NewGuid().ToString();

    public AppDbContext CreateContext(int? organisationId = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name)
            .Options;

        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(organisationId is null ? [] : [new Claim(AppDbContext.OrganisationClaim, organisationId.ToString()!)]))
            }
        };

        return new AppDbContext(options, accessor);
    }
}
