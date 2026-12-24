using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    internal SystemSettingConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("SystemSettings", SqlSchemas.App);
        builder.HasKey(x => x.Key);
        builder.Property(x => x.Key).HasMaxLength(100);
        builder.Property(x => x.Value).HasMaxLength(4000);
        builder.Property(x => x.Description).HasMaxLength(400);
        builder.Property(x => x.UpdatedBy).HasMaxLength(256);
    }
}
