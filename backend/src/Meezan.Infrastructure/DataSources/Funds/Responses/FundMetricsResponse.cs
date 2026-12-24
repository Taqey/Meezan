namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class FundMetricsResponse
{
    public decimal? Cagr { get; set; }
    public decimal? Alpha { get; set; }
    public decimal? Volatility { get; set; }
    public decimal? Consistency { get; set; }
    public decimal? MaxDrawdown { get; set; }
    public decimal? SharpeRatio { get; set; }
}
