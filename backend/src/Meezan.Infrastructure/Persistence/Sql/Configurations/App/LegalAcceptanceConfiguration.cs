using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class LegalAcceptanceConfiguration : IEntityTypeConfiguration<LegalAcceptance>
{
    internal LegalAcceptanceConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<LegalAcceptance> builder)
    {
        builder.ToTable("LegalAcceptances", SqlSchemas.App);
        builder.BelongsToUser();
        builder.HasOne<LegalDocument>().WithMany().HasForeignKey(x => x.LegalDocumentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.UserId, x.LegalDocumentId }).IsUnique();
    }
}
