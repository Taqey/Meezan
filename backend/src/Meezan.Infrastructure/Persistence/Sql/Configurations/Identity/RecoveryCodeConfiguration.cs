using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Identity;

internal sealed class RecoveryCodeConfiguration : IEntityTypeConfiguration<RecoveryCode>
{
    internal RecoveryCodeConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<RecoveryCode> builder)
    {
        builder.ToTable("RecoveryCodes", SqlSchemas.Identity);
        builder.BelongsToUser();
        builder.Property(x => x.CodeHash).HasMaxLength(128);
        builder.HasIndex(x => new { x.UserId, x.CodeHash }).IsUnique();
    }
}
