using System.Security.Claims;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Features.Devices.v1.Connection.RegisterDevice;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Connection.RegisterDevice;

public class RegisterDeviceCommandHandlerTests
{
    [Test]
    public async Task Handle_OrganisationNotFound_ReturnsNotFound()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var tokenGenerator = Substitute.For<ITokenGenerator>();
        var handler = new RegisterDeviceCommandHandler(new OrganisationRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RegisterDeviceCommand(Guid.NewGuid(), "MyPc"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.NotFound));
    }

    [Test]
    public async Task Handle_OrganisationFound_CreatesDeviceAndReturnsTokens()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var organisation = new Organisation { Hash = Guid.NewGuid() };
        dbContext.Organisations.Add(organisation);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GenerateRefreshToken().Returns("refresh-token");
        tokenGenerator.GenerateAccessToken(Arg.Any<IEnumerable<Claim>>()).Returns("access-token");

        var handler = new RegisterDeviceCommandHandler(new OrganisationRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);

        var result = await handler.Handle(new RegisterDeviceCommand(organisation.Hash, "MyPc"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().OrganisationId, Is.EqualTo(organisation.Id));
        Assert.That(result.GetSuccessValue().AccessToken, Is.EqualTo("access-token"));
        Assert.That(result.GetSuccessValue().RefreshToken, Is.EqualTo("refresh-token"));
        Assert.That(dbContext.Devices.Single().Name, Is.EqualTo("MyPc"));
        Assert.That(dbContext.Devices.Single().RefreshToken, Is.EqualTo("refresh-token"));
    }

    [Test]
    public async Task Handle_OrganisationFound_GeneratesAccessTokenWithDeviceClaims()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var organisation = new Organisation { Hash = Guid.NewGuid() };
        dbContext.Organisations.Add(organisation);
        await dbContext.SaveChangesAsync();

        var tokenGenerator = Substitute.For<ITokenGenerator>();
        tokenGenerator.GenerateRefreshToken().Returns("refresh-token");
        tokenGenerator.GenerateAccessToken(Arg.Any<IEnumerable<Claim>>()).Returns("access-token");

        var handler = new RegisterDeviceCommandHandler(new OrganisationRepository(dbContext), new UnitOfWork(dbContext), tokenGenerator, TimeProvider.System);
        await handler.Handle(new RegisterDeviceCommand(organisation.Hash, "MyPc"), CancellationToken.None);

        tokenGenerator.Received(1).GenerateAccessToken(Arg.Is<IEnumerable<Claim>>(claims =>
            claims.Any(c => c.Type == "Name" && c.Value == "MyPc") &&
            claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "Device")));
    }
}
