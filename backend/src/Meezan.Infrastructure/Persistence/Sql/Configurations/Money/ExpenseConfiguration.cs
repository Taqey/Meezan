using Meezan.Domain.Entities.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Configurations.Money;

internal sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    internal ExpenseConfiguration(NewModel _) { }

    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses", SqlSchemas.Money);
        builder.BelongsToUser();
        builder.HasOne<ExpenseCategory>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.ClientId).HasMaxLength(64);
        builder.Property(x => x.Note).HasMaxLength(200);
        builder.HasIndex(x => new { x.UserId, x.ClientId }).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.SpentOn }).IsDescending(false, true).IncludeProperties(x => new { x.Amount, x.CategoryId });
        builder.HasIndex(x => new { x.UserId, x.CategoryId, x.SpentOn }).IsDescending(false, false, true).IncludeProperties(x => x.Amount);
        builder.HasCheck("Amount", "[Amount] > 0");
    }
}
