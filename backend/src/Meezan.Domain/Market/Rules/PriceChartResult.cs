namespace Meezan.Domain.Market.Rules;

public sealed record PriceChartResult(IReadOnlyList<DateOnly> Days, IReadOnlyList<decimal> Values, decimal ChangePct, decimal Low, decimal High);
