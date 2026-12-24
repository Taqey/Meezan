using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class ShariahVerdictConfiguration : IEntityTypeConfiguration<ShariahVerdict>
{
    internal ShariahVerdictConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<ShariahVerdict> builder)
    {
        builder.ToTable("ShariahVerdicts", SqlSchemas.Market);
        builder.HasKey(x => x.StockId);
        builder.HasOne<Stock>().WithOne(x => x.Shariah).HasForeignKey<ShariahVerdict>(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.PrimitiveCollection(x => x.DecidedBy).HasMaxLength(400);
        builder.Property(x => x.ActivityAr).HasMaxLength(200);
        builder.Property(x => x.ActivityEn).HasMaxLength(200);
        builder.Property(x => x.ProhibitedIncomePct).IsPercent();
        builder.Property(x => x.InterestDebtPct).IsPercent();
        builder.Property(x => x.MusaffaRatePct).IsPercent();
        builder.Property(x => x.SpRatePct).IsPercent();
        builder.Property(x => x.AaoifiIncomePerShare).HasPrecision(18, 6);
        builder.Property(x => x.FaisalRatePct).IsPercent();
        builder.HasCheck("DecidedBy", "ISJSON([DecidedBy]) = 1 AND ([State] <> N'compliant' OR [IsManual] = 1 OR [DecidedBy] <> N'[]')");
    }
}
