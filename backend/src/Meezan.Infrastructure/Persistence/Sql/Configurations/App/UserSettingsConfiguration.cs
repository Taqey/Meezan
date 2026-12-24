using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    internal UserSettingsConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("UserSettings", SqlSchemas.App);
        builder.IsOnePerUser();
    }
}
