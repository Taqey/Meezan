using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Stocks;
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
        WithNumbers().SingleOrDefaultAsync(x => x.Ticker == ticker, cancellationToken);

    public async Task<IReadOnlyList<Stock>> GetEveryAsync(CancellationToken cancellationToken = default) => await context.Stocks.ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Stock>> GetManyAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default) =>
        await context.Stocks.Where(x => tickers.Contains(x.Ticker)).OrderBy(x => x.Ticker).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Stock>> GetManyWithNumbersAsync(IReadOnlyCollection<string>? tickers, CancellationToken cancellationToken = default) =>
        await WithNumbers().Where(x => tickers == null ? x.IsActive : tickers.Contains(x.Ticker)).OrderBy(x => x.Ticker).ToListAsync(cancellationToken);

    public void Add(Stock stock) => context.Add(stock);

    private IQueryable<Stock> WithNumbers() => context.Stocks.Include(x => x.Quote).Include(x => x.Fundamentals).Include(x => x.Valuation).Include(x => x.Levels);
}
