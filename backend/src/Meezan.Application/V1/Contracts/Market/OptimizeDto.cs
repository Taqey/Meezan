namespace Meezan.Application.V1.Contracts.Market;

public sealed record OptimizeDto(
    decimal Used,
    decimal Cash,
    IReadOnlyList<OptimizeRowDto> Rows,
    decimal Volatility,
    decimal Sharpe,
    bool Fallback,
    IReadOnlyList<string> Skipped);
