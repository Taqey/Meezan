using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class StockValuationConfiguration : IEntityTypeConfiguration<StockValuation>
{
    internal StockValuationConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<StockValuation> builder)
    {
        builder.ToTable("StockValuations", SqlSchemas.Market);
        builder.HasKey(x => x.StockId);
        builder.HasOne<Stock>().WithOne(x => x.Valuation).HasForeignKey<StockValuation>(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.PegValue).IsPrice();
        builder.Property(x => x.GrahamValue).IsPrice();
        builder.Property(x => x.Value).IsPrice();
        builder.Property(x => x.GapPct).IsPercent();
        builder.HasCheck("Positive", "[PegValue] > 0 AND [GrahamValue] > 0");
        builder.HasCheck("Chosen", "([Method] IS NULL AND [Value] IS NULL AND [GapPct] IS NULL) OR ([Method] IS NOT NULL AND [Value] > 0 AND [GapPct] IS NOT NULL)");
    }
}
