using System.Text.Json;

namespace Meezan.WebApi.Contracts.V1;

/// <summary>Any of the 13 answers.</summary>
public sealed record AssessmentBody(IReadOnlyDictionary<string, JsonElement> Answers);
