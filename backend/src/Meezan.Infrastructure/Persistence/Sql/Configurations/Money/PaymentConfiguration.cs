using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    internal PaymentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.Property(x => x.ClientId).HasMaxLength(64);
        builder.HasIndex(x => new { x.UserId, x.ClientId }).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.ReceivedOn }).IsDescending(false, true).IncludeProperties(x => new { x.Amount, x.Kind, x.Destination });
        builder.HasCheck("Amount", "[Amount] > 0");
    }
}
