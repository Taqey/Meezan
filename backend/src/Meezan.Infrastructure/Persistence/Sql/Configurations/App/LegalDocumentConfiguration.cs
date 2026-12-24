using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class LegalDocumentConfiguration : IEntityTypeConfiguration<LegalDocument>
{
    internal LegalDocumentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<LegalDocument> builder)
    {
        builder.ToTable("LegalDocuments", SqlSchemas.App);
        builder.HasIndex(x => new { x.Kind, x.Version }).IsUnique().IsDescending(false, true);
        builder.HasCheck("Version", "[Version] >= 1");
        builder.HasCheck("Sections", "ISJSON([SectionsAr]) = 1 AND ISJSON([SectionsEn]) = 1");
    }
}
