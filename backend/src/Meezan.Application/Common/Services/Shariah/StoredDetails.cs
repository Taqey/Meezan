using System.Text.Json.Serialization;

namespace Meezan.Application.Common.Services.Shariah;

public sealed record StoredDetails(
    [property: JsonPropertyName("passedCount")] int PassedCount,
    [property: JsonPropertyName("totalCount")] int TotalCount,
    [property: JsonPropertyName("viaScholarsOnly")] bool ViaScholarsOnly,
    [property: JsonPropertyName("revenue")] decimal? Revenue,
    [property: JsonPropertyName("debt")] decimal? Debt,
    [property: JsonPropertyName("missing")] List<string> Missing,
    [property: JsonPropertyName("criteria")] List<CriterionResult> Criteria);
