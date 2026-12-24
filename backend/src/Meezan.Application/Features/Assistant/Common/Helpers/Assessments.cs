using Meezan.Application.Features.Assistant.Common.Dtos;
using Meezan.Domain.Services.Assistant;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Application.Features.Assistant.Common.Helpers;

/// <summary>The 13 investing questions: which keys and values are allowed, and the typed answers once all are there.</summary>
public static class Assessments
{
    private static readonly string[] Points = ["0", "5", "10"];

    private static readonly Dictionary<string, string[]> Choices = new()
    {
        ["g"] = ["amn", "flt", "car", "edu", "grw"],
        ["n"] = ["yes", "may", "no"],
        ["h"] = ["1", "2", "4", "7"],
        ["s1"] = Points,
        ["s2"] = Points,
        ["s3"] = Points,
        ["s4"] = Points,
        ["s5"] = Points,
        ["s6"] = Points,
        ["s7"] = Points,
        ["gd"] = ["yes", "no"],
        ["sh"] = ["sh", "all"],
        ["tm"] = ["self", "off"],
    };

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } };

    public static int Total => Choices.Count;

    /// <summary>Numbers must come as numbers and words as text, as the app sends them.</summary>
    public static bool IsAllowed(string key, JsonElement value) =>
        Choices.TryGetValue(key, out var allowed)
        && value.ValueKind == (char.IsDigit(allowed[0][0]) ? JsonValueKind.Number : JsonValueKind.String)
        && allowed.Contains(value.ToString());

    public static Dictionary<string, JsonElement> Read(string json) => JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, Json) ?? [];

    public static string Write(IReadOnlyDictionary<string, JsonElement> answers) => JsonSerializer.Serialize(answers, Json);

    public static AssessmentDto ToDto(IReadOnlyDictionary<string, JsonElement> answers) => new(answers, answers.Count, Total);

    /// <summary>Null until every question is answered.</summary>
    public static AssessmentAnswers? Complete(string json) => Read(json).Count < Total ? null : JsonSerializer.Deserialize<AssessmentAnswers>(json, Json);
}
