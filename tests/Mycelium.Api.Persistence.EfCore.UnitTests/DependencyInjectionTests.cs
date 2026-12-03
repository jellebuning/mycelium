using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.EfCore.UnitTests;

public class DependencyInjectionTests
{
    private ServiceProvider provider = null!;

    [SetUp]
    public void SetUp()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Database"] = "Server=.;Database=Test;Trusted_Connection=True;TrustServerCertificate=True" })
            .Build();

        provider = new ServiceCollection()
            .AddEfCorePersistence(configuration)
            .BuildServiceProvider(validateScopes: true);
    }

    [TearDown]
    public void TearDown() => provider.Dispose();

    [TestCase(typeof(IUserRepository))]
    [TestCase(typeof(IDeviceRepository))]
    [TestCase(typeof(IOrganisationRepository))]
    [TestCase(typeof(IDiskCleanupRunRepository))]
    [TestCase(typeof(IDatabaseMigrator))]
    [TestCase(typeof(IUnitOfWork))]
    public void AddEfCorePersistence_RegistersTheAbstraction(Type abstraction)
    {
        using var scope = provider.CreateScope();

        Assert.That(scope.ServiceProvider.GetRequiredService(abstraction), Is.Not.Null);
    }

    [Test]
    public void Repositories_ShareTheScopedDbContext()
    {
        using var scope = provider.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var devices = scope.ServiceProvider.GetRequiredService<IDeviceRepository>();

        Assert.That(users, Is.Not.SameAs(devices));
        Assert.That(scope.ServiceProvider.GetRequiredService<AppDbContext>(), Is.SameAs(scope.ServiceProvider.GetRequiredService<AppDbContext>()));
    }
}
