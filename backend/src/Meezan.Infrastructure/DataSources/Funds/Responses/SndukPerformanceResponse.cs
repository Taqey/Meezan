namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class SndukPerformanceResponse
{
    public SndukPricePointDto[] Data { get; set; } = [];
    public SndukPerformanceSummaryDto? Summary { get; set; }
    public SndukPerformanceResult[]? Result { get; set; }
}
