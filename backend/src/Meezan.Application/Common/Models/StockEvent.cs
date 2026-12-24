namespace Meezan.Application.Common.Models;

/// <param name="Day">The first day the share trades without the cash, or at the new number of shares.</param>
/// <param name="Amount">Cash for each share, in pounds.</param>
/// <param name="Ratio">What older prices were multiplied by.</param>
public sealed record StockEvent(string Ticker, StockEventKind Kind, DateOnly Day, decimal? Amount = null, DateOnly? PaidOn = null, decimal? Ratio = null, bool IsApproximate = false);
