using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class SupportMessageConfiguration : IEntityTypeConfiguration<SupportMessage>
{
    internal SupportMessageConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<SupportMessage> builder)
    {
        builder.ToTable("SupportMessages", SqlSchemas.App);
        builder.BelongsToUser();
        builder.Property(x => x.Message).HasMaxLength(2000);
        builder.Property(x => x.About).HasMaxLength(200);
        builder.HasIndex(x => x.CreatedAt).HasFilter("[HandledAt] IS NULL");
        builder.HasCheck("Message", "LEN([Message]) > 0");
    }
}
