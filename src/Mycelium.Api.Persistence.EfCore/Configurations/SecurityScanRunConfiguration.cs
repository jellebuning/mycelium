using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class SecurityScanRunConfiguration : IEntityTypeConfiguration<SecurityScanRun>
{
    public void Configure(EntityTypeBuilder<SecurityScanRun> builder)
    {
        builder.Property(run => run.Error).HasMaxLength(2000);
    }
}
