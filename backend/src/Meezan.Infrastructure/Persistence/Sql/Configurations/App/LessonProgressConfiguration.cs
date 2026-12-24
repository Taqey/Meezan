using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
{
    internal LessonProgressConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<LessonProgress> builder)
    {
        builder.ToTable("LessonProgress", SqlSchemas.App);
        builder.HasKey(x => new { x.UserId, x.LessonSlug });
        builder.BelongsToUser();
        builder.Property(x => x.LessonSlug).HasMaxLength(120);
        builder.HasCheck("QuizScore", "[QuizScorePct] <= 100");
    }
}
