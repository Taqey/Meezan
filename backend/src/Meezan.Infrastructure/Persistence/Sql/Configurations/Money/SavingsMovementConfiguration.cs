using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class SavingsMovementConfiguration : IEntityTypeConfiguration<SavingsMovement>
{
    internal SavingsMovementConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<SavingsMovement> builder)
    {
        builder.ToTable("SavingsMovements", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.HasOne(x => x.SavingsAccount).WithMany().HasForeignKey(x => x.SavingsAccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Commitment).WithMany().HasForeignKey(x => x.CommitmentId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Payment).WithMany().HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.UserId, x.MovedOn }).IsDescending(false, true).IncludeProperties(x => new { x.InHandChange, x.Kind });
        builder.Property(x => x.GramsChange).HasPrecision(9, 3);
        builder.HasCheck("Changes", "[InHandChange] <> 0 OR [SavingsChange] <> 0 OR [EmergencyChange] <> 0");
        builder.HasCheck("Account", "[SavingsChange] = 0 OR [SavingsAccountId] IS NOT NULL");
    }
}
