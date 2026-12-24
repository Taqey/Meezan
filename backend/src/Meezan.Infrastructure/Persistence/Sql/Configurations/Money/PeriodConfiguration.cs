using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class PeriodConfiguration : IEntityTypeConfiguration<Period>
{
    internal PeriodConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Period> builder)
    {
        builder.ToTable("Periods", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => new { x.UserId, x.StartOn }).IsUnique().IsDescending(false, true);
        builder.HasIndex(x => x.UserId).IsUnique().HasFilter("[EndOn] IS NULL").HasDatabaseName("UX_Periods_OneOpenPerUser");
        builder.HasCheck("Dates", "[EndOn] > [StartOn]");
        builder.HasCheck("Leftover", "([LeftoverTo] IS NULL AND [LeftoverAmount] IS NULL) OR ([LeftoverTo] IS NOT NULL AND [LeftoverAmount] IS NOT NULL)");
    }
}
