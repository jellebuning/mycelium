using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore;

public class AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor? httpContextAccessor = null) : DbContext(options)
{
    public const string OrganisationClaim = "OrganisationId";

    private int? OrganisationId =>
        int.TryParse(httpContextAccessor?.HttpContext?.User.FindFirst(OrganisationClaim)?.Value, out var id) ? id : null;

    public DbSet<Organisation> Organisations { get; init; }
    public DbSet<User> Users { get; init; }
    public DbSet<Device> Devices { get; init; }
    public DbSet<DeviceInformation> DeviceInformation { get; init; }
    public DbSet<DeviceSecurity> DeviceSecurities { get; init; }
    public DbSet<DeviceDisk> DeviceDisks { get; init; }
    public DbSet<DeviceSoftware> DeviceSoftware { get; init; }
    public DbSet<DiskCleanupRun> DiskCleanupRuns { get; init; }
    public DbSet<DiskCleanupRunTarget> DiskCleanupRunTargets { get; init; }
    public DbSet<RestartRun> RestartRuns { get; init; }
    public DbSet<RemoteAccessRun> RemoteAccessRuns { get; init; }
    public DbSet<SecurityScanRun> SecurityScanRuns { get; init; }
    public DbSet<TimeSyncRun> TimeSyncRuns { get; init; }
    public DbSet<JobDefinition> JobDefinitions { get; init; }
    public DbSet<DeviceJobOverride> DeviceJobOverrides { get; init; }
    public DbSet<ModuleStatus> ModuleStatuses { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Device>().HasQueryFilter(device => OrganisationId == null || device.OrganisationId == OrganisationId);
        modelBuilder.Entity<Organisation>().HasQueryFilter(organisation => OrganisationId == null || organisation.Id == OrganisationId);
        modelBuilder.Entity<User>().HasQueryFilter(user => OrganisationId == null || user.OrganisationId == OrganisationId);
    }
}
