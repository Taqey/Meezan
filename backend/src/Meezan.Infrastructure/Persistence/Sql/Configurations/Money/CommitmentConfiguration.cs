using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class CommitmentConfiguration : IEntityTypeConfiguration<Commitment>
{
    internal CommitmentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Commitment> builder)
    {
        builder.ToTable("Commitments", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.Ignore(x => x.IsFinished);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.YearlyRatePct).IsPercent();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => new { x.UserId, x.NextDue }).HasFilter("[RemovedAt] IS NULL");
        builder.HasCheck("Amounts", "[Amount] > 0 AND [AlreadyReserved] >= 0");
        builder.HasCheck("CashPrice", "[CashPrice] > 0");
        builder.HasCheck("Rate", "[YearlyRatePct] BETWEEN 0 AND 1000");
        builder.HasCheck("EveryMonths", "[EveryMonths] BETWEEN 0 AND 60");
        builder.HasCheck("PaymentsLeft", "[PaymentsLeft] >= 0 AND ([PaymentsTotal] IS NULL OR [PaymentsLeft] <= [PaymentsTotal])");
        builder.HasCheck("Gameya", "([Type] = N'gameya' AND [GameyaStartMonth] IS NOT NULL AND [GameyaPayout] > 0 AND [GameyaPayout] IS NOT NULL AND [GameyaPayoutMonth] >= [GameyaStartMonth] AND [GameyaPayoutMonth] IS NOT NULL) OR ([Type] <> N'gameya' AND [GameyaStartMonth] IS NULL AND [GameyaPayout] IS NULL AND [GameyaPayoutMonth] IS NULL AND [PayoutReceivedOn] IS NULL)");
    }
}
