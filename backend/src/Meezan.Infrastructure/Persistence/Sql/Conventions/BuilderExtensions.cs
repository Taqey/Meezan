using Meezan.Infrastructure.Persistence.Sql.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Meezan.Infrastructure.Persistence.Sql.Conventions;

internal static class BuilderExtensions
{
    private const string UserId = "UserId";

    public static PropertyBuilder<T> IsPrice<T>(this PropertyBuilder<T> property) => property.HasPrecision(18, 4);

    public static PropertyBuilder<T> IsPercent<T>(this PropertyBuilder<T> property) => property.HasPrecision(9, 4);

    /// <summary>Many rows per user, all deleted with the account.</summary>
    public static void BelongsToUser<T>(this EntityTypeBuilder<T> builder) where T : class =>
        builder.HasOne<MeezanUser>().WithMany().HasForeignKey(UserId).OnDelete(DeleteBehavior.Cascade);

    /// <summary>One row per user, keyed by the account and deleted with it.</summary>
    public static void IsOnePerUser<T>(this EntityTypeBuilder<T> builder) where T : class
    {
        builder.HasKey(UserId);
        builder.HasOne<MeezanUser>().WithOne().HasForeignKey<T>(UserId).OnDelete(DeleteBehavior.Cascade);
    }

    public static void HasCheck<T>(this EntityTypeBuilder<T> builder, string name, string sql) where T : class =>
        builder.ToTable(table => table.HasCheckConstraint($"CK_{builder.Metadata.GetTableName()}_{name}", sql));
}
