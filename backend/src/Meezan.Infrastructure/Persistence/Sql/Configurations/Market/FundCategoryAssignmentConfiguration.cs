using Meezan.Domain.Entities.Funds;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Market;

internal sealed class FundCategoryAssignmentConfiguration : IEntityTypeConfiguration<FundCategoryAssignment>
{
    internal FundCategoryAssignmentConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<FundCategoryAssignment> builder)
    {
        builder.ToTable("FundCategoryAssignments", SqlSchemas.Market);
        builder.HasKey(x => x.FundId);
        builder.HasOne<Fund>().WithOne(x => x.Category).HasForeignKey<FundCategoryAssignment>(x => x.FundId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<FundCategory>().WithMany().HasForeignKey(x => x.FundCategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.AssignedBy).HasMaxLength(256);
    }
}
