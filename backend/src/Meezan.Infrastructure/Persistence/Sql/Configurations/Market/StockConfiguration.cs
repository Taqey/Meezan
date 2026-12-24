using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    internal StockConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stocks", SqlSchemas.Market);
        builder.Property(x => x.Ticker).HasMaxLength(16);
        builder.Property(x => x.OfficialNameAr).HasMaxLength(200);
        builder.Property(x => x.OfficialNameEn).HasMaxLength(200);
        builder.Property(x => x.DisplayName).HasMaxLength(100);
        builder.Property(x => x.DisplayNameEn).HasMaxLength(100);
        builder.Property(x => x.NameAr).HasMaxLength(200).HasComputedColumnSql("COALESCE([DisplayName], [OfficialNameAr])", stored: true);
        builder.Property(x => x.NameEn).HasMaxLength(200).HasComputedColumnSql("COALESCE([DisplayNameEn], [OfficialNameEn], [DisplayName], [OfficialNameAr])", stored: true);
        builder.Property(x => x.Logo).HasMaxLength(300);
        builder.Property(x => x.Currency).HasMaxLength(3).IsFixedLength();
        builder.HasIndex(x => x.Ticker).IsUnique();
        builder.HasCheck("Ticker", "LEN([Ticker]) > 0");
        builder.HasOne(x => x.Sector).WithMany().HasForeignKey(x => x.SectorId).OnDelete(DeleteBehavior.Restrict);
    }
}
