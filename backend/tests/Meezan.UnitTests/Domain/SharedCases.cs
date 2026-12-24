using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.UnitTests.Domain;

/// <summary>Reads the case files shared with packages/core and compares results the way JSON would.</summary>
internal static class SharedCases
{
    private const double Tolerance = 0.0051;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static TheoryData<string, string> Names(string file)
    {
        var data = new TheoryData<string, string>();
        foreach (var rule in Load(file).EnumerateObject())
            foreach (var item in rule.Value.EnumerateArray())
                data.Add(rule.Name, item.GetProperty("name").GetString()!);
        return data;
    }

    public static IEnumerable<string> Rules(string file) => Load(file).EnumerateObject().Select(p => p.Name).Order();

    public static void Check(string file, string rule, string name, IReadOnlyDictionary<string, Func<JsonElement, object?>> rules)
    {
        var item = Load(file).GetProperty(rule).EnumerateArray().Single(c => c.GetProperty("name").GetString() == name);
        var actual = JsonSerializer.SerializeToElement(rules[rule](item.GetProperty("input")), Json);
        Compare(actual, item.GetProperty("expected"), rule);
    }

    public static T Read<T>(JsonElement element) => element.Deserialize<T>(Json)!;

    private static JsonElement Load(string file)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Cases", file + ".json")));
        return document.RootElement.Clone();
    }

    private static void Compare(JsonElement actual, JsonElement expected, string path)
    {
        Assert.True(actual.ValueKind == expected.ValueKind || (IsBoolean(actual) && IsBoolean(expected)), $"{path}: {actual} instead of {expected}");
        switch (expected.ValueKind)
        {
            case JsonValueKind.Number:
                Assert.True(Math.Abs(actual.GetDouble() - expected.GetDouble()) <= Tolerance, $"{path}: {actual} instead of {expected}");
                break;
            case JsonValueKind.Object:
                Assert.Equal(expected.EnumerateObject().Select(p => p.Name).Order(), actual.EnumerateObject().Select(p => p.Name).Order());
                foreach (var property in expected.EnumerateObject()) Compare(actual.GetProperty(property.Name), property.Value, $"{path}.{property.Name}");
                break;
            case JsonValueKind.Array:
                Assert.Equal(expected.GetArrayLength(), actual.GetArrayLength());
                foreach (var (left, right) in actual.EnumerateArray().Zip(expected.EnumerateArray())) Compare(left, right, path + "[]");
                break;
            default:
                Assert.True(actual.ToString() == expected.ToString(), $"{path}: {actual} instead of {expected}");
                break;
        }
    }

    private static bool IsBoolean(JsonElement element) => element.ValueKind is JsonValueKind.True or JsonValueKind.False;
}
