namespace Meezan.Application.Features.Stocks.Queries.GetStock;

/// <param name="ExDay">The first day the share trades without this cash: whoever held it before that day gets it.</param>
/// <param name="Amount">For each share, in pounds.</param>
/// <param name="YieldPct">Of the current price.</param>
public sealed record StockDividendDto(DateOnly ExDay, decimal Amount, DateOnly? PaidOn = null, decimal? YieldPct = null);
