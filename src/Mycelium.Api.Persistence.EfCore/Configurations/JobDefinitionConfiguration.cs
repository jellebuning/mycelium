using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycelium.Api.Persistence.Entities;

namespace Mycelium.Api.Persistence.EfCore.Configurations;

public class JobDefinitionConfiguration : IEntityTypeConfiguration<JobDefinition>
{
    public void Configure(EntityTypeBuilder<JobDefinition> builder)
    {
        builder.Property(definition => definition.Key).HasMaxLength(64);
        builder.Property(definition => definition.Cron).HasMaxLength(100);
        builder.HasIndex(definition => new { definition.OrganisationId, definition.Key }).IsUnique();
    }
}
