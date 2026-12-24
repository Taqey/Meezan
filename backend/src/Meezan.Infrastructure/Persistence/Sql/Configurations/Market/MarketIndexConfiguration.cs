using Meezan.Domain.Entities.Indices;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class MarketIndexConfiguration : IEntityTypeConfiguration<MarketIndex>
{
    internal MarketIndexConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<MarketIndex> builder)
    {
        builder.ToTable("Indices", SqlSchemas.Market);
        builder.Property(x => x.Code).HasMaxLength(16);
        builder.Property(x => x.OfficialNameAr).HasMaxLength(200);
        builder.Property(x => x.NameAr).HasMaxLength(60);
        builder.Property(x => x.NameEn).HasMaxLength(60);
        builder.Property(x => x.Value).IsPrice();
        builder.Property(x => x.ChangePct).IsPercent();
        builder.Property(x => x.Source).HasMaxLength(60);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasMany(x => x.Constituents).WithOne().HasForeignKey(x => x.IndexId).OnDelete(DeleteBehavior.Cascade);
    }
}
