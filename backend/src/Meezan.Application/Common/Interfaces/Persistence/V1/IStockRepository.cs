using Meezan.Domain.Market;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface IStockRepository
{
    Task<int?> FindIdAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>Unknown tickers are left out.</summary>
    Task<IReadOnlyDictionary<string, int>> FindIdsAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default);
    Task<Stock?> GetAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>With its quote, fundamentals, valuation and levels.</summary>
    Task<Stock?> GetWithNumbersAsync(string ticker, CancellationToken cancellationToken = default);
    void Add(Stock stock);
}
