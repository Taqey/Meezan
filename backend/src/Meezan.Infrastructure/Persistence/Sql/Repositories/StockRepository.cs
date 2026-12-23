using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.Market;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class StockRepository(MeezanDbContext context) : IStockRepository
{
    public Task<int?> FindIdAsync(string ticker, CancellationToken cancellationToken = default) =>
        context.Stocks.Where(x => x.Ticker == ticker).Select(x => (int?)x.Id).SingleOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<string, int>> FindIdsAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default) =>
        await context.Stocks.Where(x => tickers.Contains(x.Ticker)).ToDictionaryAsync(x => x.Ticker, x => x.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);

    public Task<Stock?> GetAsync(string ticker, CancellationToken cancellationToken = default) =>
        context.Stocks.SingleOrDefaultAsync(x => x.Ticker == ticker, cancellationToken);

    public Task<Stock?> GetWithNumbersAsync(string ticker, CancellationToken cancellationToken = default) =>
        context.Stocks.Include(x => x.Quote).Include(x => x.Fundamentals).Include(x => x.Valuation).Include(x => x.Levels)
            .SingleOrDefaultAsync(x => x.Ticker == ticker, cancellationToken);

    public void Add(Stock stock) => context.Add(stock);
}
