using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class DiskCleanupRunConfiguration : IEntityTypeConfiguration<DiskCleanupRun>
{
    public void Configure(EntityTypeBuilder<DiskCleanupRun> builder)
    {
        builder.Property(run => run.Error).HasMaxLength(2000);
    }
}
