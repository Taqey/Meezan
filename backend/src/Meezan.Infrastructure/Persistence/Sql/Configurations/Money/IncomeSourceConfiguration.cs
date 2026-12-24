using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class IncomeSourceConfiguration : IEntityTypeConfiguration<IncomeSource>
{
    internal IncomeSourceConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<IncomeSource> builder)
    {
        builder.ToTable("IncomeSources", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => new { x.UserId, x.Kind }).IsUnique();
        builder.HasCheck("Amount", "[UsualAmount] >= 0");
        builder.HasCheck("Payday", "([FromDay] IS NULL AND [ToDay] IS NULL) OR ([Kind] = N'salary' AND [FromDay] IS NOT NULL AND [ToDay] IS NOT NULL AND [FromDay] BETWEEN 1 AND 31 AND [ToDay] BETWEEN 1 AND 31)");
    }
}
