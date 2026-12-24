using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class IndexConstituentConfiguration : IEntityTypeConfiguration<IndexConstituent>
{
    internal IndexConstituentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<IndexConstituent> builder)
    {
        builder.ToTable("IndexConstituents", SqlSchemas.Market);
        builder.HasKey(x => new { x.IndexId, x.StockId });
        builder.HasOne<Stock>().WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.WeightPct).IsPercent();
        builder.HasCheck("Weight", "[WeightPct] BETWEEN 0 AND 100");
    }
}
