using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class TimeSyncRunConfiguration : IEntityTypeConfiguration<TimeSyncRun>
{
    public void Configure(EntityTypeBuilder<TimeSyncRun> builder)
    {
        builder.Property(run => run.Error).HasMaxLength(2000);
    }
}
