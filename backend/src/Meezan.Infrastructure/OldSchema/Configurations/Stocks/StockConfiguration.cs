using Meezan.Infrastructure.OldSchema.Entities.Stocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.OldSchema.Configurations.Stocks;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stocks");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Ticker)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.Ticker)
            .IsUnique();

        builder.Property(e => e.NameAr)
            .HasMaxLength(250);

        builder.Property(e => e.NameEn)
            .HasMaxLength(250);

        builder.Property(e => e.DataStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);
        // NOTE: Do NOT use HasDefaultValue() or HasDefaultValueSql() here.
        // In EF Core, any HasDefaultValue* call on a non-nullable property automatically
        // implies ValueGeneratedOnAdd(), which causes EF to generate a concurrency-check
        // WHERE clause on every UPDATE (WHERE DataStatus = @original), resulting in
        // DbUpdateConcurrencyException (0 rows affected) on every scrape commit.
        // The DB-level DEFAULT 'Active' is set directly in the migration SQL instead.
        // The Stock entity's C# initializer (DataStatus = StockDataStatus.Active) ensures
        // new inserts always send the correct value explicitly.

        // IsActive: same pattern — no HasDefaultValue() to avoid ValueGeneratedOnAdd().
        // DB-level DEFAULT (1) is applied in the migration SQL.
        // The C# initialiser (IsActive = true) ensures correct value is sent on INSERT.
        builder.Property(e => e.IsActive)
            .IsRequired();

        // IsManual: same pattern — no HasDefaultValue().
        // DB-level DEFAULT (0) is applied in the migration SQL.
        // The C# initialiser (IsManual = false) ensures correct value is sent on INSERT.
        builder.Property(e => e.IsManual)
            .IsRequired();

        builder.Property(e => e.DeactivatedAt);

        builder.Property(e => e.DeactivationReason)
            .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasOne(e => e.Sector)
            .WithMany(s => s.Stocks)
            .HasForeignKey(e => e.SectorId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => new { e.SectorId, e.IsActive, e.DataStatus });
    }
}
