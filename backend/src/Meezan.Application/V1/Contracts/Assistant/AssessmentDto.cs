using System.Text.Json;

namespace Meezan.Application.V1.Contracts.Assistant;

/// <summary>Answer keys and values as in the prototype's IQ list.</summary>
public sealed record AssessmentDto(
    IReadOnlyDictionary<string, JsonElement> Answers,
    int Answered,
    int Total);
