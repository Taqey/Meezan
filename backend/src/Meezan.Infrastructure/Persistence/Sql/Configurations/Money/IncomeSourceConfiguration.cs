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
    }
}
