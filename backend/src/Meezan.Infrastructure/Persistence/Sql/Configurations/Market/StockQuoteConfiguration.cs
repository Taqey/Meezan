using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class StockQuoteConfiguration : IEntityTypeConfiguration<StockQuote>
{
    internal StockQuoteConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<StockQuote> builder)
    {
        builder.ToTable("StockQuotes", SqlSchemas.Market);
        builder.HasKey(x => x.StockId);
        builder.HasOne<Stock>().WithOne(x => x.Quote).HasForeignKey<StockQuote>(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.Price).IsPrice();
        builder.Property(x => x.ChangePct).IsPercent();
        builder.Property(x => x.Open).IsPrice();
        builder.Property(x => x.High).IsPrice();
        builder.Property(x => x.Low).IsPrice();
        builder.Property(x => x.Source).HasMaxLength(60);
        builder.HasCheck("Price", "[Price] > 0");
        builder.HasCheck("Range", "[High] >= [Low]");
        builder.HasCheck("MarketCap", "[MarketCap] >= 0");
    }
}
