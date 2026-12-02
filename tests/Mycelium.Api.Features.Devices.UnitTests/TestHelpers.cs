using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.EfCore;
using NSubstitute;

namespace Mycelium.Api.Features.Devices.UnitTests;

internal static class TestDbContextFactory
{
    public static AppDbContext Create() => Create(Guid.NewGuid().ToString(), organisationId: null);

    public static AppDbContext Create(string databaseName, int? organisationId)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var claims = organisationId is null ? [] : new[] { new Claim(AppDbContext.OrganisationClaim, organisationId.ToString()!) };
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims)) } };

        return new AppDbContext(options, accessor);
    }
}

internal static class TestHttpContextAccessorFactory
{
    public static IHttpContextAccessor ForDevice(int deviceId)
    {
        var identity = new ClaimsIdentity([new Claim("Id", deviceId.ToString())]);
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };

        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(httpContext);
        return accessor;
    }

    public static IHttpContextAccessor Anonymous()
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(new DefaultHttpContext());
        return accessor;
    }
}
