using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mycelium.Api.DevSeeder.Seeding;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.EfCore;

// Development only: migrates the database and creates the organisation the development worker registers with.
// It is a separate program, so the API and production contain no seed code and no fixed hash.
var builder = Host.CreateApplicationBuilder(args);

if (!Guid.TryParse(builder.Configuration["OrganisationHash"], out var organisationHash))
{
    await Console.Error.WriteLineAsync("The OrganisationHash setting must be a GUID.");
    return 1;
}

builder.Services.AddEfCorePersistence(builder.Configuration);
builder.Services.AddTransient<OrganisationSeeder>();

using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();

await scope.ServiceProvider.GetRequiredService<IDatabaseMigrator>().MigrateAsync();
var created = await scope.ServiceProvider.GetRequiredService<OrganisationSeeder>().SeedAsync(organisationHash);

Console.WriteLine(created ? $"Created organisation {organisationHash}." : $"Organisation {organisationHash} already exists.");
return 0;
