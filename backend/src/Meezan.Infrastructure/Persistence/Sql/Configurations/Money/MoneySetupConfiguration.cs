using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class MoneySetupConfiguration : IEntityTypeConfiguration<MoneySetup>
{
    internal MoneySetupConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<MoneySetup> builder)
    {
        builder.ToTable("MoneySetups", SqlSchemas.Money);
        builder.IsOnePerUser();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasCheck("Essentials", "[PlannedEssentials] >= 0");
    }
}
