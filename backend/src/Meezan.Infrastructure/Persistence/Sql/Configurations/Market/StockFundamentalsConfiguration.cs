using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class StockFundamentalsConfiguration : IEntityTypeConfiguration<StockFundamentals>
{
    internal StockFundamentalsConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<StockFundamentals> builder)
    {
        builder.ToTable("StockFundamentals", SqlSchemas.Market);
        builder.HasKey(x => x.StockId);
        builder.HasOne<Stock>().WithOne(x => x.Fundamentals).HasForeignKey<StockFundamentals>(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.Eps).IsPrice();
        builder.Property(x => x.Bvps).IsPrice();
        builder.Property(x => x.Pe).IsPercent();
        builder.Property(x => x.Pb).IsPercent();
        builder.Property(x => x.Peg).IsPercent();
        builder.Property(x => x.EarningsGrowthPct).IsPercent();
        builder.Property(x => x.RevenueGrowthPct).IsPercent();
        builder.Property(x => x.NominalValue).IsPrice();
        builder.Property(x => x.GrowthSource).HasMaxLength(60);
        builder.Property(x => x.Source).HasMaxLength(60);
        builder.HasCheck("Shares", "[SharesOutstanding] > 0");
    }
}
