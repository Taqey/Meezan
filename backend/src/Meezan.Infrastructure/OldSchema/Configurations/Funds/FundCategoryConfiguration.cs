using Meezan.Infrastructure.OldSchema.Entities.Funds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.OldSchema.Configurations.Funds;

public class FundCategoryConfiguration : IEntityTypeConfiguration<FundCategory>
{
    public void Configure(EntityTypeBuilder<FundCategory> builder)
    {
        builder.ToTable("FundCategories");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.NameAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.NameEn)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(e => e.Slug)
            .IsUnique();

        builder.Property(e => e.Icon)
            .HasMaxLength(50);

        builder.Property(e => e.Color)
            .HasMaxLength(20);

        builder.Property(e => e.IsAutoDerived)
            .IsRequired();

        builder.Property(e => e.IsIndexTracking)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.AutoRuleJson)
            .HasMaxLength(2000);

        builder.Property(e => e.IsVisible)
            .IsRequired();

        builder.Property(e => e.DisplayOrder)
            .IsRequired();

        builder.Property(e => e.IsDeleted)
            .IsRequired();

        builder.Property(e => e.DeletedAt);

        builder.Property(e => e.DeletedReason)
            .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(100);

        builder.Property(e => e.UpdatedBy)
            .HasMaxLength(100);

        builder.HasMany(e => e.Overrides)
            .WithOne(o => o.Category)
            .HasForeignKey(o => o.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
