namespace Meezan.Infrastructure.Persistence.Queries.Indices;

internal sealed class FreshRow
{
    public int Id { get; init; }
    public string? ShariahStatus { get; init; }
    public decimal? ClosingPrice { get; init; }
    public string? Currency { get; init; }
    public decimal? ChangePct { get; init; }
    public decimal? FairValue { get; init; }
    public string? PriceComparison { get; init; }
    public decimal? FairValueDiffPct { get; init; }
    public bool HasShariahBoard { get; init; }
    public bool CoreOk { get; init; }
    public decimal? MarketCap { get; init; }
}
