using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IStockRepository
{
    Task<int?> FindIdAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>Unknown tickers are left out.</summary>
    Task<IReadOnlyDictionary<string, int>> FindIdsAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default);
    Task<Stock?> GetAsync(string ticker, CancellationToken cancellationToken = default);

    /// <summary>With its quote, fundamentals, valuation and levels.</summary>
    Task<Stock?> GetWithNumbersAsync(string ticker, CancellationToken cancellationToken = default);
    /// <summary>Active or not, without numbers.</summary>
    Task<IReadOnlyList<Stock>> GetEveryAsync(CancellationToken cancellationToken = default);

    /// <summary>Unknown tickers are left out.</summary>
    Task<IReadOnlyList<Stock>> GetManyAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default);

    /// <summary>With numbers. Null tickers means every active stock.</summary>
    Task<IReadOnlyList<Stock>> GetManyWithNumbersAsync(IReadOnlyCollection<string>? tickers, CancellationToken cancellationToken = default);
    void Add(Stock stock);
}
