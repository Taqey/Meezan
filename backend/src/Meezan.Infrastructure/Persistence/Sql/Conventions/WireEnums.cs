using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Meezan.Domain.Money;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Conventions;

/// <summary>
/// Enums are stored as the text the API uses (ownerDraw, capital_preservation), so a Dapper query returns the contract value as it is.
/// Every enum column gets a CHECK with its allowed values.
/// </summary>
public static class WireEnums
{
    public const int MaxLength = 24;
    private static readonly string[] Namespaces = ["Meezan.Domain.Identity", "Meezan.Domain.Market", "Meezan.Domain.Money", "Meezan.Domain.Assistant", "Meezan.Domain.App"];

    internal static IReadOnlyList<Type> All { get; } =
        [.. typeof(Expense).Assembly.GetTypes().Where(t => t.IsEnum && Namespaces.Contains(t.Namespace))];

    public static string ToText<TEnum>(TEnum value) where TEnum : struct, Enum => ToText((Enum)value);

    public static TEnum Parse<TEnum>(string text) where TEnum : struct, Enum
    {
        foreach (var value in Enum.GetValues<TEnum>())
        {
            if (ToText(value) == text) return value;
        }

        throw new FormatException($"'{text}' is not a {typeof(TEnum).Name}.");
    }

    internal static void AddCheckConstraints(ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes().ToList())
        {
            foreach (var property in entity.GetProperties())
            {
                var type = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (!All.Contains(type)) continue;
                var allowed = string.Join(", ", Enum.GetValues(type).Cast<Enum>().Select(value => $"N'{ToText(value)}'"));
                builder.Entity(entity.ClrType).ToTable(table => table.HasCheckConstraint($"CK_{entity.GetTableName()}_{property.Name}", $"[{property.Name}] IN ({allowed})"));
            }
        }
    }

    private static string ToText(Enum value) =>
        value.GetType().GetField(value.ToString())!.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name
        ?? JsonNamingPolicy.CamelCase.ConvertName(value.ToString());
}
