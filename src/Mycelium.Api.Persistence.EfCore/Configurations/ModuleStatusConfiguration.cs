using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class ModuleStatusConfiguration : IEntityTypeConfiguration<ModuleStatus>
{
    public void Configure(EntityTypeBuilder<ModuleStatus> builder)
    {
        builder.Property(status => status.Key).HasMaxLength(64);
        builder.Property(status => status.LastError).HasMaxLength(2000);
        builder.HasIndex(status => new { status.DeviceId, status.Key }).IsUnique();
        builder.HasOne(status => status.Device)
            .WithMany()
            .HasForeignKey(status => status.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
