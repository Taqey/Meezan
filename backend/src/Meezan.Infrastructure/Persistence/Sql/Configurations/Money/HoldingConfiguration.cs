using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class HoldingConfiguration : IEntityTypeConfiguration<Holding>
{
    internal HoldingConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Holding> builder)
    {
        builder.ToTable("Holdings", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.HasOne(x => x.SavingsAccount).WithMany().HasForeignKey(x => x.SavingsAccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.UserId, x.AssetClass }).IncludeProperties(x => x.Amount);
        builder.HasCheck("Amount", "[Amount] > 0");
    }
}
