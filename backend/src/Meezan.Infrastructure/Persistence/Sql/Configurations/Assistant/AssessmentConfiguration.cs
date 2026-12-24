using Meezan.Domain.Entities.Assistant;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Assistant;

internal sealed class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    internal AssessmentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Assessment> builder)
    {
        builder.ToTable("Assessments", SqlSchemas.Assistant);
        builder.BelongsToUser();
        builder.Property(x => x.Answers).HasMaxLength(2000);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => new { x.UserId, x.Version }).IsUnique().IsDescending(false, true);
        builder.HasCheck("Answers", "ISJSON([Answers]) = 1");
        builder.HasCheck("Amounts", "([MonthlyAmount] IS NULL OR [MonthlyAmount] >= 0) AND [LumpSum] >= 0");
    }
}
