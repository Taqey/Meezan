using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class SavingsAccountConfiguration : IEntityTypeConfiguration<SavingsAccount>
{
    internal SavingsAccountConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<SavingsAccount> builder)
    {
        builder.ToTable("SavingsAccounts", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.Property(x => x.Place).HasMaxLength(100);
        builder.Property(x => x.Grams).HasPrecision(9, 3);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.UserId).HasFilter("[RemovedAt] IS NULL").IncludeProperties(x => new { x.Kind, x.Amount, x.CountsForEmergency }).HasDatabaseName("IX_SavingsAccounts_Active");
        builder.HasIndex(x => new { x.UserId, x.Id });
        builder.HasCheck("Amount", "[Amount] >= 0");
        builder.HasCheck("Gold", "([Grams] IS NULL AND [Karat] IS NULL) OR ([Grams] >= 0 AND [Grams] IS NOT NULL AND [Karat] IS NOT NULL AND [Karat] IN (24, 22, 21, 18, 14) AND [Kind] = N'gold')");
    }
}
