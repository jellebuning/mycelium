using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.EfCore.Repositories;

namespace Mycelium.Api.Persistence.EfCore;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddEfCorePersistence(IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Database")));

            services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();

            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IDeviceRepository, DeviceRepository>();
            services.AddTransient<IOrganisationRepository, OrganisationRepository>();
            services.AddTransient<DiskCleanupRunRepository>();
            services.AddTransient<IDiskCleanupRunRepository>(sp => sp.GetRequiredService<DiskCleanupRunRepository>());
            services.AddTransient<IJobRunRepository>(sp => sp.GetRequiredService<DiskCleanupRunRepository>());
            services.AddTransient<RestartRunRepository>();
            services.AddTransient<IRestartRunRepository>(sp => sp.GetRequiredService<RestartRunRepository>());
            services.AddTransient<IJobRunRepository>(sp => sp.GetRequiredService<RestartRunRepository>());
            services.AddTransient<RemoteAccessRunRepository>();
            services.AddTransient<IRemoteAccessRunRepository>(sp => sp.GetRequiredService<RemoteAccessRunRepository>());
            services.AddTransient<IJobRunRepository>(sp => sp.GetRequiredService<RemoteAccessRunRepository>());
            services.AddTransient<SecurityScanRunRepository>();
            services.AddTransient<ISecurityScanRunRepository>(sp => sp.GetRequiredService<SecurityScanRunRepository>());
            services.AddTransient<IJobRunRepository>(sp => sp.GetRequiredService<SecurityScanRunRepository>());
            services.AddTransient<TimeSyncRunRepository>();
            services.AddTransient<ITimeSyncRunRepository>(sp => sp.GetRequiredService<TimeSyncRunRepository>());
            services.AddTransient<IJobRunRepository>(sp => sp.GetRequiredService<TimeSyncRunRepository>());
            services.AddTransient<IJobDefinitionRepository, JobDefinitionRepository>();
            services.AddTransient<IDeviceJobOverrideRepository, DeviceJobOverrideRepository>();
            services.AddTransient<IModuleStatusRepository, ModuleStatusRepository>();

            return services;
        }
    }
}
