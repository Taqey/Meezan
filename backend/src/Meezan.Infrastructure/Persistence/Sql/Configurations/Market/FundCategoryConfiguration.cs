using Meezan.Domain.Entities.Funds;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class FundCategoryConfiguration : IEntityTypeConfiguration<FundCategory>
{
    internal FundCategoryConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<FundCategory> builder)
    {
        builder.ToTable("FundCategories", SqlSchemas.Market);
        builder.Property(x => x.Slug).HasMaxLength(60);
        builder.Property(x => x.NameAr).HasMaxLength(100);
        builder.Property(x => x.NameEn).HasMaxLength(100);
        builder.Property(x => x.NoteAr).HasMaxLength(200);
        builder.Property(x => x.NoteEn).HasMaxLength(200);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasOne<FundCategory>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasCheck("Parent", "[ParentId] <> [Id]");
    }
}
