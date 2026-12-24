using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
{
    internal DeviceTokenConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<DeviceToken> builder)
    {
        builder.ToTable("DeviceTokens", SqlSchemas.App);
        builder.BelongsToUser();
        builder.Property(x => x.Token).HasMaxLength(300);
        builder.HasIndex(x => x.Token).IsUnique();
    }
}
