using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Authentication;
using Mycelium.Api.Features.Identity.v1.Register;
using Mycelium.Api.Persistence.EfCore;
using Mycelium.Api.Persistence.EfCore.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Api.TestSupport;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.Register;

public class RegisterUserCommandHandlerTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Test]
    public async Task Handle_EmailAlreadyInUse_ShouldReturnForbidden()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Organisations.Add(new Organisation
        {
            Hash = Guid.NewGuid(),
            Users = new List<User>
            {
                new() { Email = "existing@example.com", Password = "hash" }
            }
        });
        await dbContext.SaveChangesAsync();

        var handler = new RegisterUserCommandHandler(new UserRepository(dbContext), new OrganisationRepository(dbContext), new UnitOfWork(dbContext), new BCryptPasswordHasher(), new OtpNetTotpService());

        var result = await handler.Handle(new RegisterUserCommand("EXISTING@example.com", "password123"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.Forbidden));
    }

    [Test]
    public async Task Handle_NewEmail_ShouldCreateOrganisationAndUser()
    {
        await using var dbContext = CreateDbContext();
        var handler = new RegisterUserCommandHandler(new UserRepository(dbContext), new OrganisationRepository(dbContext), new UnitOfWork(dbContext), new BCryptPasswordHasher(), new OtpNetTotpService());

        var result = await handler.Handle(new RegisterUserCommand("new@example.com", "password123"), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.GetSuccessValue().Email, Is.EqualTo("new@example.com"));

        var organisation = await dbContext.Organisations.Include(o => o.Users).SingleAsync();
        var user = organisation.Users.Single();

        Assert.That(user.Email, Is.EqualTo("new@example.com"));
        Assert.That(BCrypt.Net.BCrypt.Verify("password123", user.Password), Is.True);
        Assert.That(user.TwoFactorToken, Is.Not.Null.And.Not.Empty);
        Assert.That(organisation.Hash, Is.Not.EqualTo(Guid.Empty));
    }
}
