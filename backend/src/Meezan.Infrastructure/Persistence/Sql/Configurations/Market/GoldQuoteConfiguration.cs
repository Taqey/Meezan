using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class GoldQuoteConfiguration : IEntityTypeConfiguration<GoldQuote>
{
    internal GoldQuoteConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<GoldQuote> builder)
    {
        builder.ToTable("GoldQuotes", SqlSchemas.Market);
        builder.HasKey(x => x.Karat);
        builder.Property(x => x.Karat).ValueGeneratedNever();
        builder.Property(x => x.PricePerGram).IsPrice();
        builder.Property(x => x.BuyPerGram).IsPrice();
        builder.Property(x => x.Source).HasMaxLength(100);
        builder.HasCheck("Karat", "[Karat] BETWEEN 1 AND 24");
        builder.HasCheck("Price", "[PricePerGram] > 0");
        builder.HasCheck("Buy", "[BuyPerGram] IS NULL OR ([BuyPerGram] > 0 AND [BuyPerGram] <= [PricePerGram])");
    }
}
