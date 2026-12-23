using Meezan.Domain.Market;
using Meezan.Domain.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class PortfolioPickConfiguration : IEntityTypeConfiguration<PortfolioPick>
{
    internal PortfolioPickConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<PortfolioPick> builder)
    {
        builder.ToTable("PortfolioPicks", SqlSchemas.Money);
        builder.HasKey(x => new { x.UserId, x.StockId });
        builder.BelongsToUser();
        builder.HasOne<Stock>().WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
    }
}
