using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        // The device owns these one-to-one rows: the key sits on the child, so deleting a device deletes them.
        builder.HasOne(device => device.DeviceInformation)
            .WithOne()
            .HasForeignKey<DeviceInformation>("DeviceId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(device => device.DeviceSecurity)
            .WithOne()
            .HasForeignKey<DeviceSecurity>("DeviceId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(device => device.Disks)
            .WithOne()
            .HasForeignKey("DeviceId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(device => device.Software)
            .WithOne()
            .HasForeignKey("DeviceId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
