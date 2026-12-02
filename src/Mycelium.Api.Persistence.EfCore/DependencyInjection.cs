using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.EfCore.Repositories;

namespace Mycelium.Api.Persistence.EfCore;

public static class DependencyInjection
{
    public static IServiceCollection AddEfCorePersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Database")));

        services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();

        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<IDeviceRepository, DeviceRepository>();
        services.AddTransient<IOrganisationRepository, OrganisationRepository>();
        services.AddTransient<IDiskCleanupRunRepository, DiskCleanupRunRepository>();

        return services;
    }
}
