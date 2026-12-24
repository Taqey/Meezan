using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class ShariahOpinionConfiguration : IEntityTypeConfiguration<ShariahOpinion>
{
    internal ShariahOpinionConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<ShariahOpinion> builder)
    {
        builder.ToTable("ShariahOpinions", SqlSchemas.Market);
        builder.HasOne<Stock>().WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.Property(x => x.Source).HasMaxLength(40);
        builder.Property(x => x.Percentage).IsPercent();
        builder.Property(x => x.Note).HasMaxLength(1000);
        builder.Property(x => x.DocumentUrl).HasMaxLength(400);
        builder.HasIndex(x => new { x.StockId, x.Source }).IsUnique();
    }
}
