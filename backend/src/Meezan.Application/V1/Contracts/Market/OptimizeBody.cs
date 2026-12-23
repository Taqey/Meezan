namespace Meezan.Application.V1.Contracts.Market;

public sealed record OptimizeBody(
    IReadOnlyList<string> Tickers,
    decimal Amount,
    decimal CapPercent);
