using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class SndukAnalysisResponse
{
    public SndukScoresDto? Scores { get; set; }
    public SndukRawMetricsDto? RawMetrics { get; set; }
    public JsonElement? Weights { get; set; }
    public SndukExplanationsDto? Explanations { get; set; }
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CalculatedAt { get; set; }
    public SndukAnalysisResult[]? Result { get; set; }
}
