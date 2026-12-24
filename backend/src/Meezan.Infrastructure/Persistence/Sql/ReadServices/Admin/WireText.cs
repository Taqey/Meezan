using Meezan.Infrastructure.Persistence.Sql.Conventions;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin;

/// <summary>Database text to contract values.</summary>
internal static class WireText
{
    public static string Of<TEnum>(TEnum value) where TEnum : struct, Enum => WireEnums.ToText(value);

    public static TEnum Parse<TEnum>(string text) where TEnum : struct, Enum => WireEnums.Parse<TEnum>(text);

    public static DateTime Utc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    public static DateTime? Utc(DateTime? value) => value is { } known ? Utc(known) : null;
}
