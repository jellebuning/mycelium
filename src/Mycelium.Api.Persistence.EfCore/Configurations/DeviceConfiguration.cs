using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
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
