using Meezan.Domain.Entities.Assistant;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Assistant;

internal sealed class AssumptionConfiguration : IEntityTypeConfiguration<Assumption>
{
    internal AssumptionConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Assumption> builder)
    {
        builder.ToTable("Assumptions", SqlSchemas.Assistant);
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).HasMaxLength(60);
        builder.Property(x => x.Value).IsPercent();
        builder.Property(x => x.Source).HasMaxLength(200);
        builder.Property(x => x.UpdatedBy).HasMaxLength(256);
    }
}
