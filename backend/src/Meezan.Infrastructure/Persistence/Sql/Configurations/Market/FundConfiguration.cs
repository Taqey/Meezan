using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Indices;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class FundConfiguration : IEntityTypeConfiguration<Fund>
{
    internal FundConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Fund> builder)
    {
        builder.ToTable("Funds", SqlSchemas.Market);
        builder.Property(x => x.Code).HasMaxLength(16);
        builder.Property(x => x.OfficialNameAr).HasMaxLength(250);
        builder.Property(x => x.OfficialNameEn).HasMaxLength(250);
        builder.Property(x => x.DisplayName).HasMaxLength(100);
        builder.Property(x => x.DisplayNameEn).HasMaxLength(100);
        builder.Property(x => x.NameAr).HasMaxLength(250).HasComputedColumnSql("COALESCE([DisplayName], [OfficialNameAr])", stored: true);
        builder.Property(x => x.NameEn).HasMaxLength(250).HasComputedColumnSql("COALESCE([DisplayNameEn], [OfficialNameEn], [DisplayName], [OfficialNameAr])", stored: true);
        builder.Property(x => x.Logo).HasMaxLength(300);
        builder.Property(x => x.Currency).HasMaxLength(3).IsFixedLength();
        builder.Property(x => x.ManagementFeePct).IsPercent();
        builder.Property(x => x.MinimumAr).HasMaxLength(60);
        builder.Property(x => x.MinimumEn).HasMaxLength(60);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasCheck("Code", "LEN([Code]) > 0");
        builder.HasCheck("RiskLevel", "[RiskLevel] BETWEEN 1 AND 3");
        builder.HasCheck("Fee", "[ManagementFeePct] > 0 AND [ManagementFeePct] <= 100");
        builder.HasOne(x => x.AssetManager).WithMany().HasForeignKey(x => x.AssetManagerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MarketIndex>().WithMany().HasForeignKey(x => x.TracksIndexId).OnDelete(DeleteBehavior.Restrict);
    }
}
