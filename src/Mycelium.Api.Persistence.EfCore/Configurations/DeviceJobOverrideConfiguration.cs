using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class DeviceJobOverrideConfiguration : IEntityTypeConfiguration<DeviceJobOverride>
{
    public void Configure(EntityTypeBuilder<DeviceJobOverride> builder)
    {
        builder.Property(deviceOverride => deviceOverride.Key).HasMaxLength(64);
        builder.Property(deviceOverride => deviceOverride.Cron).HasMaxLength(100);
        builder.HasIndex(deviceOverride => new { deviceOverride.DeviceId, deviceOverride.Key }).IsUnique();
        builder.HasOne(deviceOverride => deviceOverride.Device)
            .WithMany()
            .HasForeignKey(deviceOverride => deviceOverride.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
