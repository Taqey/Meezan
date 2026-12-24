using Meezan.Application.Features.Assistant.Common.Helpers;
using System.Text.Json;

namespace Meezan.Migrate.Moves;

/// <summary>Reads the free JSON the old site stored. Every value is checked, because any client could have written it.</summary>
internal static class ProfileReader
{
    private const decimal Largest = 1_000_000_000;

    private static readonly Dictionary<string, int> Horizons = new() { ["short"] = 1, ["under_2"] = 1, ["2_to_3"] = 2, ["3_to_5"] = 4, ["long"] = 7, ["6_to_10"] = 7, ["over_10"] = 7 };
    private static readonly Dictionary<string, string> NeedsCash = new() { ["yes"] = "yes", ["maybe"] = "may", ["no"] = "no" };
    private static readonly Dictionary<string, string> Gold = new() { ["not"] = "no", ["somewhat"] = "yes", ["very"] = "yes" };
    private static readonly Dictionary<string, string> Follows = new() { ["self_directed"] = "self", ["hands_off"] = "off" };

    /// <summary>Null when it is not a filled JSON object.</summary>
    public static ProfileFacts? Read(string json)
    {
        if (Parse(json) is not { ValueKind: JsonValueKind.Object } profile || !profile.EnumerateObject().Any()) return null;
        var answers = new Dictionary<string, object?>
        {
            ["n"] = Mapped(profile, "liquidityRisk", NeedsCash),
            ["h"] = Text(profile, "horizon") is { } horizon && Horizons.TryGetValue(horizon, out var years) ? years : null,
            ["gd"] = Mapped(profile, "goldPreference", Gold),
            ["sh"] = Find(profile, "halalOnly")?.ValueKind switch { JsonValueKind.True => "sh", JsonValueKind.False => "all", _ => null },
            ["tm"] = Mapped(profile, "experienceMode", Follows)
        };
        if (Find(profile, "behavioralScores") is { ValueKind: JsonValueKind.Array } scores && scores.GetArrayLength() == 7)
        {
            for (var i = 0; i < 7; i++) answers[$"s{i + 1}"] = scores[i].ValueKind == JsonValueKind.Number && scores[i].TryGetInt32(out var score) ? score : null;
        }

        var valid = answers.Where(x => x.Value is not null).Select(x => (x.Key, Value: JsonSerializer.SerializeToElement(x.Value))).Where(x => Assessments.IsAllowed(x.Key, x.Value)).ToDictionary(x => x.Key, x => x.Value);
        return new(Money(profile, "monthlyEssentials"), Money(profile, "cashSavings"), valid);
    }

    /// <summary>The texts of a JSON array: plain ones, or the name inside each object.</summary>
    public static IEnumerable<string> Names(string json) =>
        Parse(json) is not { ValueKind: JsonValueKind.Array } list ? [] : list.EnumerateArray()
            .Select(x => x.ValueKind == JsonValueKind.String ? x.GetString() : Text(x, "ticker") ?? Text(x, "symbol") ?? Text(x, "code") ?? Text(x, "slug"))
            .Where(x => !string.IsNullOrWhiteSpace(x) && x.Length <= 120).Select(x => x!.Trim());

    private static JsonElement? Parse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<JsonElement>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static decimal? Money(JsonElement item, string name) =>
        Find(item, name) is { ValueKind: JsonValueKind.Number } value && value.TryGetDecimal(out var amount) && amount is > 0 and < Largest ? decimal.Round(amount, 2) : null;

    private static string? Mapped(JsonElement item, string name, Dictionary<string, string> map) => Text(item, name) is { } text ? map.GetValueOrDefault(text) : null;

    private static string? Text(JsonElement item, string name) => Find(item, name) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;

    private static JsonElement? Find(JsonElement item, string name) => item.ValueKind == JsonValueKind.Object && item.TryGetProperty(name, out var value) ? value : null;
}
