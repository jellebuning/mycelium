using NUnit.Framework;
using Testcontainers.MsSql;

namespace Mycelium.Api.Persistence.EfCore.IntegrationTests;

[SetUpFixture]
public sealed class SqlServerContainerFixture
{
    private static MsSqlContainer? container;

    public static string ConnectionString =>
        container?.GetConnectionString() ?? throw new InvalidOperationException("The SQL Server container is not running.");

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        try
        {
            container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
            await container.StartAsync();
        }
        catch (Exception exception) when (exception.GetType().Name == "DockerUnavailableException")
        {
            Assert.Ignore($"Docker is not available, so the SQL Server tests are skipped: {exception.Message}");
        }
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        if (container is not null)
        {
            await container.DisposeAsync();
        }
    }
}
