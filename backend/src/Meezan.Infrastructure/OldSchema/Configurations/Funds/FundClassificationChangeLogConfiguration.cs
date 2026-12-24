using Meezan.Infrastructure.OldSchema.Entities.Funds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.OldSchema.Configurations.Funds;

public class FundClassificationChangeLogConfiguration : IEntityTypeConfiguration<FundClassificationChangeLog>
{
    public void Configure(EntityTypeBuilder<FundClassificationChangeLog> builder)
    {
        builder.ToTable("FundClassificationChangeLogs");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FundId)
            .IsRequired(false);

        builder.Property(e => e.NodeId)
            .IsRequired(false);

        builder.Property(e => e.Action)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.PerformedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Reason)
            .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.HasOne(e => e.Fund)
            .WithMany()
            .HasForeignKey(e => e.FundId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.Node)
            .WithMany(n => n.ChangeLogs)
            .HasForeignKey(e => e.NodeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.NodeId);
        builder.HasIndex(e => e.FundId);
        builder.HasIndex(e => e.CreatedAt);
    }
}
