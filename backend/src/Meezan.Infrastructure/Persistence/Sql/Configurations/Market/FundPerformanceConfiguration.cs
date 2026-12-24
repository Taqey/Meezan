using Meezan.Domain.Entities.Funds;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class FundPerformanceConfiguration : IEntityTypeConfiguration<FundPerformance>
{
    internal FundPerformanceConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<FundPerformance> builder)
    {
        builder.ToTable("FundPerformance", SqlSchemas.Market);
        builder.HasKey(x => x.FundId);
        builder.HasOne<Fund>().WithOne(x => x.Performance).HasForeignKey<FundPerformance>(x => x.FundId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.Price).IsPrice();
        builder.Property(x => x.ChangePct).IsPercent();
        builder.Property(x => x.ReturnYtd).IsPercent();
        builder.Property(x => x.Return3M).IsPercent();
        builder.Property(x => x.Return6M).IsPercent();
        builder.Property(x => x.Return1Y).IsPercent();
        builder.Property(x => x.Return3Y).IsPercent();
        builder.Property(x => x.Volatility).IsPercent();
        builder.Property(x => x.MaxDrawdown).IsPercent();
        builder.Property(x => x.Consistency).IsPercent();
        builder.Property(x => x.Score).IsPercent();
        builder.HasCheck("Price", "[Price] > 0");
        builder.HasCheck("Risk", "[Volatility] >= 0 AND [MaxDrawdown] BETWEEN 0 AND 100");
        builder.HasCheck("Size", "[Size] >= 0");
    }
}
