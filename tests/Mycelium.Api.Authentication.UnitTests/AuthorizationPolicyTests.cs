using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Mycelium.Api.Authentication.UnitTests;

public class AuthorizationPolicyTests
{
    private ServiceProvider provider = null!;

    [SetUp]
    public void SetUp()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = new string('k', 64), ["Jwt:Issuer"] = "i", ["Jwt:Audience"] = "a" })
            .Build();

        provider = new ServiceCollection()
            .AddLogging()
            .AddJwtAuthentication(configuration)
            .BuildServiceProvider();
    }

    [TearDown]
    public void TearDown() => provider.Dispose();

    [TestCase("User", true, true)]
    [TestCase("User", false, false)]
    [TestCase("Device", true, true)]
    [TestCase("Device", false, false)]
    public async Task Policy_RequiresTheRoleAndTheOrganisationClaim(string role, bool withOrganisation, bool expected)
    {
        var claims = new List<Claim> { new(ClaimTypes.Role, role) };
        if (withOrganisation)
        {
            claims.Add(new Claim("OrganisationId", "1"));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));

        var result = await provider.GetRequiredService<IAuthorizationService>().AuthorizeAsync(principal, role);

        Assert.That(result.Succeeded, Is.EqualTo(expected));
    }
}
