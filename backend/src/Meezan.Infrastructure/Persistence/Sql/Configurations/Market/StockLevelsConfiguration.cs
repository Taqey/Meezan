using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class StockLevelsConfiguration : IEntityTypeConfiguration<StockLevels>
{
    internal StockLevelsConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<StockLevels> builder)
    {
        builder.ToTable("StockLevels", SqlSchemas.Market);
        builder.HasKey(x => x.StockId);
        builder.HasOne<Stock>().WithOne(x => x.Levels).HasForeignKey<StockLevels>(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.S2).IsPrice();
        builder.Property(x => x.S1).IsPrice();
        builder.Property(x => x.Pivot).IsPrice();
        builder.Property(x => x.R1).IsPrice();
        builder.Property(x => x.R2).IsPrice();
        builder.HasCheck("Order", "[S2] <= [S1] AND [S1] <= [Pivot] AND [Pivot] <= [R1] AND [R1] <= [R2]");
    }
}
