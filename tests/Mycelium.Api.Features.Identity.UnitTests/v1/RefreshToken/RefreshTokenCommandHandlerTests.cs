using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Features.Identity.v1.RefreshToken;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.RefreshToken;

public class RefreshTokenCommandHandlerTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static ClaimsPrincipal CreatePrincipal(string id, string role)
    {
        var identity = new ClaimsIdentity([new Claim("Id", id), new Claim(ClaimTypes.Role, role)]);
        return new ClaimsPrincipal(identity);
    }

    [Test]
    public async Task Handle_UserRoleValidRefreshToken_ShouldReturnSuccessAndRotateToken()
    {
        await using var dbContext = CreateDbContext();
        var user = new User
        {
            OrganisationId = 1,
            Email = "user@example.com",
            Password = "hash",
            RefreshToken = "valid-refresh-token",
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(1)
        };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken("expired-access-token").Returns(CreatePrincipal(user.Id.ToString(), "User"));
        tokenGenerator.GenerateRefreshToken().Returns("new-refresh-token");
        tokenGenerator.GenerateAccessToken(Arg.Any<IEnumerable<Claim>>()).Returns("new-access-token");

        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RefreshTokenCommand("expired-access-token", "valid-refresh-token"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().AccessToken, Is.EqualTo("new-access-token"));
        Assert.That(result.GetSuccessValue().RefreshToken, Is.EqualTo("new-refresh-token"));
        Assert.That(user.RefreshToken, Is.EqualTo("new-refresh-token"));
    }

    [Test]
    public async Task Handle_UserRoleMismatchedRefreshToken_ShouldReturnValidationError()
    {
        await using var dbContext = CreateDbContext();
        var user = new User
        {
            OrganisationId = 1,
            Email = "user@example.com",
            Password = "hash",
            RefreshToken = "valid-refresh-token",
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(1)
        };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken(Arg.Any<string>()).Returns(CreatePrincipal(user.Id.ToString(), "User"));

        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RefreshTokenCommand("expired-access-token", "wrong-refresh-token"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Validation));
    }

    [Test]
    public async Task Handle_UserRoleExpiredRefreshToken_ShouldReturnValidationError()
    {
        await using var dbContext = CreateDbContext();
        var user = new User
        {
            OrganisationId = 1,
            Email = "user@example.com",
            Password = "hash",
            RefreshToken = "valid-refresh-token",
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(-1)
        };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken(Arg.Any<string>()).Returns(CreatePrincipal(user.Id.ToString(), "User"));

        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RefreshTokenCommand("expired-access-token", "valid-refresh-token"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Validation));
    }

    [Test]
    public async Task Handle_DeviceRoleValidRefreshToken_ShouldReturnSuccessAndRotateToken()
    {
        await using var dbContext = CreateDbContext();
        var device = new Device
        {
            OrganisationId = 1,
            Name = "TestDevice",
            RefreshToken = "valid-refresh-token"
        };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken(Arg.Any<string>()).Returns(CreatePrincipal(device.Id.ToString(), "Device"));
        tokenGenerator.GenerateRefreshToken().Returns("new-refresh-token");
        tokenGenerator.GenerateAccessToken(Arg.Any<IEnumerable<Claim>>()).Returns("new-access-token");

        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RefreshTokenCommand("expired-access-token", "valid-refresh-token"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(device.RefreshToken, Is.EqualTo("new-refresh-token"));
    }

    [Test]
    public async Task Handle_DeviceRoleMismatchedRefreshToken_ShouldReturnValidationError()
    {
        await using var dbContext = CreateDbContext();
        var device = new Device
        {
            OrganisationId = 1,
            Name = "TestDevice",
            RefreshToken = "valid-refresh-token"
        };
        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken(Arg.Any<string>()).Returns(CreatePrincipal(device.Id.ToString(), "Device"));

        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RefreshTokenCommand("expired-access-token", "wrong-refresh-token"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Validation));
    }

    [Test]
    public void Handle_UnknownRole_ShouldThrowInvalidOperationException()
    {
        var dbContext = CreateDbContext();
        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken(Arg.Any<string>()).Returns(CreatePrincipal("1", "Unknown"));

        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await handler.Handle(new RefreshTokenCommand("expired-access-token", "token"), CancellationToken.None));
    }

    [TestCase("User")]
    [TestCase("Device")]
    public async Task Handle_ReissuedAccessToken_CarriesTheOrganisationClaimFromTheStoredRecord(string role)
    {
        await using var dbContext = CreateDbContext();
        int id;
        if (role == "User")
        {
            var user = new User { OrganisationId = 42, Email = "u@example.com", Password = "hash", RefreshToken = "valid", RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(1) };
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
            id = user.Id;
        }
        else
        {
            var device = new Device { OrganisationId = 42, Name = "D", RefreshToken = "valid" };
            dbContext.Devices.Add(device);
            await dbContext.SaveChangesAsync();
            id = device.Id;
        }

        var staleClaims = CreatePrincipal(id.ToString(), role);
        ((ClaimsIdentity)staleClaims.Identity!).AddClaim(new Claim("OrganisationId", "999"));
        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GetPrincipalFromExpiredToken(Arg.Any<string>()).Returns(staleClaims);
        tokenGenerator.GenerateRefreshToken().Returns("new-refresh-token");
        IEnumerable<Claim>? issued = null;
        tokenGenerator.GenerateAccessToken(Arg.Do<IEnumerable<Claim>>(claims => issued = claims.ToList())).Returns("new-access-token");
        var handler = new RefreshTokenCommandHandler(new UserRepository(dbContext), new DeviceRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RefreshTokenCommand("expired", "valid"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(issued!.Where(claim => claim.Type == "OrganisationId").Select(claim => claim.Value), Is.EqualTo(new[] { "42" }));
    }
}
