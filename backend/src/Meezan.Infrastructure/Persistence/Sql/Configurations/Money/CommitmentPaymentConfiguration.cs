using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class CommitmentPaymentConfiguration : IEntityTypeConfiguration<CommitmentPayment>
{
    internal CommitmentPaymentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<CommitmentPayment> builder)
    {
        builder.ToTable("CommitmentPayments", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.HasOne(x => x.Commitment).WithMany().HasForeignKey(x => x.CommitmentId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.UserId, x.PaidOn }).IsDescending(false, true).IncludeProperties(x => new { x.Amount, x.Kind, x.CommitmentId });
        builder.HasIndex(x => new { x.CommitmentId, x.PaidOn }).IsDescending(false, true);
        builder.HasCheck("Amount", "[Amount] > 0 AND [ReservedBefore] >= 0");
    }
}
