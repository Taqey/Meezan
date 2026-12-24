using Meezan.Domain.Entities.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.App;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    internal OutboxMessageConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages", SqlSchemas.App);
        builder.Property(x => x.Type).HasMaxLength(60);
        builder.Property(x => x.LastError).HasMaxLength(1000);
        builder.HasIndex(x => new { x.AvailableAt, x.Id }).HasFilter("[ProcessedAt] IS NULL");
        builder.HasIndex(x => x.ProcessedAt).HasFilter("[ProcessedAt] IS NOT NULL");
        builder.HasCheck("Payload", "ISJSON([Payload]) = 1");
    }
}
