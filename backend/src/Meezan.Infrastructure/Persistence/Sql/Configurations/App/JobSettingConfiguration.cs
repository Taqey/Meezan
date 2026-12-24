using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class JobSettingConfiguration : IEntityTypeConfiguration<JobSetting>
{
    internal JobSettingConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<JobSetting> builder)
    {
        builder.ToTable("JobSettings", SqlSchemas.App);
        builder.HasKey(x => x.Name);
        builder.Property(x => x.Name).HasMaxLength(60);
        builder.Property(x => x.Schedule).HasMaxLength(60);
        builder.Property(x => x.UpdatedBy).HasMaxLength(256);
    }
}
