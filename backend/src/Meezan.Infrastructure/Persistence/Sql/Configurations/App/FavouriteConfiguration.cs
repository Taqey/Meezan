using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class FavouriteConfiguration : IEntityTypeConfiguration<Favourite>
{
    internal FavouriteConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Favourite> builder)
    {
        builder.ToTable("Favourites", SqlSchemas.App);
        builder.BelongsToUser();
        builder.HasOne<Stock>().WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Fund>().WithMany().HasForeignKey(x => x.FundId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.UserId, x.StockId }).IsUnique().HasFilter("[StockId] IS NOT NULL");
        builder.HasIndex(x => new { x.UserId, x.FundId }).IsUnique().HasFilter("[FundId] IS NOT NULL");
        builder.HasIndex(x => new { x.UserId, x.CreatedAt }).IsDescending(false, true).IncludeProperties(x => new { x.StockId, x.FundId });
        builder.HasCheck("Target", "([StockId] IS NULL AND [FundId] IS NOT NULL) OR ([StockId] IS NOT NULL AND [FundId] IS NULL)");
    }
}
