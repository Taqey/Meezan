using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    internal AlertConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts", SqlSchemas.App);
        builder.BelongsToUser();
        builder.HasOne<Stock>().WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Fund>().WithMany().HasForeignKey(x => x.FundId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.Threshold).IsPrice();
        builder.HasIndex(x => new { x.UserId, x.CreatedAt }).IsDescending(false, true);
        builder.HasCheck("Target", "([StockId] IS NULL AND [FundId] IS NOT NULL) OR ([StockId] IS NOT NULL AND [FundId] IS NULL)");
        builder.HasCheck("Threshold", "([Rule] IN (N'priceAbove', N'priceBelow') AND [Threshold] IS NOT NULL AND [Threshold] > 0) OR ([Rule] NOT IN (N'priceAbove', N'priceBelow') AND [Threshold] IS NULL)");
    }
}
