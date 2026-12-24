using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class SectorConfiguration : IEntityTypeConfiguration<Sector>
{
    internal SectorConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Sector> builder)
    {
        builder.ToTable("Sectors", SqlSchemas.Market);
        builder.Property(x => x.Slug).HasMaxLength(60);
        builder.Property(x => x.NameAr).HasMaxLength(100);
        builder.Property(x => x.NameEn).HasMaxLength(100);
        builder.Property(x => x.Icon).HasMaxLength(40);
        builder.HasIndex(x => x.Slug).IsUnique();
    }
}
