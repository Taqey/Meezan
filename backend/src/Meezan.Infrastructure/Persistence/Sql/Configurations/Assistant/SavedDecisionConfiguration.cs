using Meezan.Domain.Entities.Assistant;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Assistant;

internal sealed class SavedDecisionConfiguration : IEntityTypeConfiguration<SavedDecision>
{
    internal SavedDecisionConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<SavedDecision> builder)
    {
        builder.ToTable("SavedDecisions", SqlSchemas.Assistant);
        builder.BelongsToUser();
        builder.Property(x => x.Tool).HasMaxLength(40);
        builder.Property(x => x.Inputs).HasMaxLength(2000);
        builder.HasIndex(x => new { x.UserId, x.SavedAt }).IsDescending(false, true);
        builder.HasCheck("Inputs", "ISJSON([Inputs]) = 1");
    }
}
