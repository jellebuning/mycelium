using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Mycelium.Api.IntegrationTests.Common;
using NUnit.Framework;

namespace Mycelium.Api.IntegrationTests.Device.Authentication;

/// <summary>The worker refreshes its token only on a 401 with the body "Expired JWT", so the API must tell an expired token from an invalid one.</summary>
public class TokenChallengeTests
{
    private const string PingUri = "/api/v1/devices/1/ping";

    [TestCase("Bearer")]
    [TestCase("bearer")]
    public async Task ExpiredToken_ShouldReturnUnauthorizedExpiredJwt(string scheme)
    {
        await using var scope = new TestScope();
        scope.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme, CreateToken(scope, TimeSpan.FromMinutes(-30)));

        var response = await scope.Client.PostAsync(PingUri, content: null);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("Expired JWT"));
    }

    [Test]
    public async Task TokenSignedWithAnotherKey_ShouldReturnUnauthorizedInvalidJwt()
    {
        await using var scope = new TestScope();
        scope.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(scope, TimeSpan.FromMinutes(30), "another-signing-key-that-is-long-enough-123"));

        var response = await scope.Client.PostAsync(PingUri, content: null);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("Invalid JWT"));
    }

    // Signed like the API does, with a lifetime past the default clock skew of five minutes.
    private static string CreateToken(TestScope scope, TimeSpan lifetime, string? key = null)
    {
        var configuration = scope.Fixture.Services.GetRequiredService<IConfiguration>();
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? configuration["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;
        var expires = now.Add(lifetime);

        var token = new JwtSecurityToken(
            configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            [new Claim(ClaimTypes.Role, "Device")],
            notBefore: now.AddHours(-1),
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
