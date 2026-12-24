using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class EmergencyAccountConfiguration : IEntityTypeConfiguration<EmergencyAccount>
{
    internal EmergencyAccountConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<EmergencyAccount> builder)
    {
        builder.ToTable("EmergencyAccounts", SqlSchemas.Money);
        builder.IsOnePerUser();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasCheck("Amount", "[Amount] >= 0");
    }
}
