using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class RestartRunConfiguration : IEntityTypeConfiguration<RestartRun>
{
    public void Configure(EntityTypeBuilder<RestartRun> builder)
    {
        builder.Property(run => run.Error).HasMaxLength(2000);
    }
}
