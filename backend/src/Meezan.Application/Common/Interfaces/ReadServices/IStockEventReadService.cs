using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IStockEventReadService
{
    /// <summary>Events of one share between two days, both included, oldest first.</summary>
    Task<IReadOnlyList<StockEvent>> ReadAsync(string ticker, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    /// <summary>The newest cash dividends of one share, newest first, coming ones included.</summary>
    Task<IReadOnlyList<StockEvent>> GetDividendsAsync(string ticker, int count, CancellationToken cancellationToken = default);

    /// <summary>Cash each share paid after the first day and up to the last one, by ticker.</summary>
    Task<IReadOnlyDictionary<string, decimal>> GetCashAsync(DateOnly after, DateOnly to, CancellationToken cancellationToken = default);

    /// <summary>Dividends of these shares whose day has not come, nearest first.</summary>
    Task<IReadOnlyList<UpcomingDividend>> GetUpcomingAsync(IReadOnlyCollection<string> tickers, DateOnly today, CancellationToken cancellationToken = default);
}
