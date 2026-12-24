using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    internal ExpenseCategoryConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.ToTable("ExpenseCategories", SqlSchemas.Money);
        builder.Property(x => x.Slug).HasMaxLength(60);
        builder.Property(x => x.NameAr).HasMaxLength(60);
        builder.Property(x => x.NameEn).HasMaxLength(60);
        builder.PrimitiveCollection(x => x.Keywords).HasMaxLength(1000);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.UsualRank).IsUnique().HasFilter("[UsualRank] IS NOT NULL");
        builder.HasOne<ExpenseCategory>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasCheck("Parent", "[ParentId] <> [Id]");
        builder.HasCheck("Usual", "([UsualRank] IS NULL AND [UsualAmount] IS NULL) OR ([UsualRank] IS NOT NULL AND [UsualAmount] > 0)");
    }
}
