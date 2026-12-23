using System.Globalization;
using System.Text.Json;

namespace Meezan.Seed;

internal static class JsonExtensions
{
    public static string? Text(this JsonElement item, string name) =>
        Find(item, name) is { ValueKind: JsonValueKind.String } value && !string.IsNullOrWhiteSpace(value.GetString()) ? value.GetString()!.Trim() : null;

    public static string RequiredText(this JsonElement item, string name) =>
        item.Text(name) ?? throw new InvalidOperationException($"The source has no '{name}'.");

    public static decimal? Number(this JsonElement item, string name) =>
        Find(item, name) is { ValueKind: JsonValueKind.Number } value ? value.GetDecimal() : null;

    public static double? Double(this JsonElement item, string name) =>
        Find(item, name) is { ValueKind: JsonValueKind.Number } value ? value.GetDouble() : null;

    public static bool? Flag(this JsonElement item, string name) => Find(item, name)?.ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => null
    };

    public static IEnumerable<JsonElement> Items(this JsonElement item, string name) =>
        Find(item, name) is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray() : [];

    /// <summary>The source sends UTC times, with or without the zone.</summary>
    public static DateTime? Time(this JsonElement item, string name) =>
        DateTime.TryParse(item.Text(name), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var time) ? time : null;

    public static DateOnly? Day(this JsonElement item, string name) => item.Time(name) is { } time ? DateOnly.FromDateTime(time) : null;

    public static JsonElement? Find(this JsonElement item, string name) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(name, out var value) ? value : null;
}
