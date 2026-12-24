using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Identity;

internal sealed class PersonalDetailsConfiguration : IEntityTypeConfiguration<PersonalDetails>
{
    internal PersonalDetailsConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<PersonalDetails> builder)
    {
        builder.ToTable("PersonalDetails", SqlSchemas.Identity);
        builder.IsOnePerUser();
        builder.Property(x => x.FirstName).HasMaxLength(60);
        builder.Property(x => x.LastName).HasMaxLength(60);
        builder.HasCheck("BirthYear", "[BirthYear] BETWEEN 1900 AND 2100");
        builder.HasCheck("Dependants", "[Dependants] <= 30");
    }
}
