using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class RemoteAccessRunConfiguration : IEntityTypeConfiguration<RemoteAccessRun>
{
    public void Configure(EntityTypeBuilder<RemoteAccessRun> builder)
    {
        builder.Property(run => run.Error).HasMaxLength(2000);
        builder.Property(run => run.ConnectionId).HasMaxLength(200);
    }
}
