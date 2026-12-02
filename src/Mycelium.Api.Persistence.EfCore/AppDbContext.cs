using Microsoft.EntityFrameworkCore;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Organisation> Organisations { get; init; }
    public DbSet<User> Users { get; init; }
    public DbSet<Device> Devices { get; init; }
    public DbSet<DeviceInformation> DeviceInformation { get; init; }
    public DbSet<DeviceSecurity> DeviceSecurities { get; init; }
    public DbSet<DeviceDisk> DeviceDisks { get; init; }
    public DbSet<DeviceSoftware> DeviceSoftware { get; init; }
    public DbSet<DiskCleanupRun> DiskCleanupRuns { get; init; }
    public DbSet<DiskCleanupRunTarget> DiskCleanupRunTargets { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
