using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Identity;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    internal RefreshTokenConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", SqlSchemas.Identity);
        builder.BelongsToUser();
        builder.Property(x => x.TokenHash).HasMaxLength(88);
        builder.HasIndex(x => x.TokenHash).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.FamilyId });
        builder.HasCheck("Expiry", "[ExpiresAt] > [CreatedAt]");
    }
}
