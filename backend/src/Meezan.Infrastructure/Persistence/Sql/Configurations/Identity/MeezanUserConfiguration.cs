using Meezan.Infrastructure.Persistence.Sql.Identity;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Identity;

internal sealed class MeezanUserConfiguration : IEntityTypeConfiguration<MeezanUser>
{
    internal MeezanUserConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<MeezanUser> builder)
    {
        builder.ToTable("Users", SqlSchemas.Identity);
        builder.Property(x => x.PhoneNumber).HasMaxLength(32);
        builder.HasIndex(x => x.NormalizedEmail).HasDatabaseName("EmailIndex").IsUnique();
    }
}
