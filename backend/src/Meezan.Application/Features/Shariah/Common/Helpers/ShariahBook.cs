using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Shariah.Common.Helpers;

/// <summary>Every stock with its verdict and opinions, for work on many stocks at once.</summary>
public sealed class ShariahBook
{
    private readonly IUnitOfWork _work;
    private readonly DateTime _now;
    private readonly Dictionary<string, Stock> _stocks;
    private readonly Dictionary<int, ShariahVerdict> _verdicts;
    private readonly Dictionary<int, Dictionary<string, ShariahOpinion>> _opinions;

    private ShariahBook(IUnitOfWork work, DateTime now, IReadOnlyList<Stock> stocks, IReadOnlyList<ShariahVerdict> verdicts, IReadOnlyList<ShariahOpinion> opinions)
    {
        (_work, _now) = (work, now);
        _stocks = stocks.ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        _verdicts = verdicts.ToDictionary(x => x.StockId);
        _opinions = opinions.GroupBy(x => x.StockId).ToDictionary(x => x.Key, x => x.ToDictionary(o => o.Source));
    }

    private readonly HashSet<int> _withNewState = [];

    /// <summary>Ids of the stocks that became compliant, non-compliant or unknown while this book was open.</summary>
    public IReadOnlyCollection<int> WithNewState => _withNewState;

    public IReadOnlyCollection<Stock> Stocks => _stocks.Values;

    public static async Task<ShariahBook> OpenAsync(IUnitOfWork work, DateTime now, CancellationToken cancellationToken) =>
        new(work, now, await work.Stocks.GetEveryAsync(cancellationToken), await work.Shariah.GetEveryVerdictAsync(cancellationToken), await work.Shariah.GetEveryOpinionAsync(cancellationToken));

    public Stock? Find(string ticker) => _stocks.GetValueOrDefault(ticker.Trim());

    public ShariahVerdict? ExistingVerdict(Stock stock) => _verdicts.GetValueOrDefault(stock.Id);

    public ShariahVerdict Verdict(Stock stock)
    {
        if (_verdicts.TryGetValue(stock.Id, out var verdict)) return verdict;
        _verdicts[stock.Id] = verdict = VerdictMapping.New(stock.Id, _now);
        _work.Shariah.Add(verdict);
        return verdict;
    }

    public ShariahOpinion Opinion(Stock stock, string source)
    {
        if (!_opinions.TryGetValue(stock.Id, out var known)) _opinions[stock.Id] = known = [];
        if (known.TryGetValue(source, out var opinion)) return opinion;
        known[source] = opinion = new ShariahOpinion { StockId = stock.Id, Source = source };
        _work.Shariah.Add(opinion);
        return opinion;
    }

    public bool RemoveOpinion(Stock stock, string source)
    {
        if (!_opinions.TryGetValue(stock.Id, out var known) || !known.Remove(source, out var opinion)) return false;
        _work.Shariah.Remove(opinion);
        return true;
    }

    /// <summary>True when the verdict is now different.</summary>
    public bool Revise(Stock stock)
    {
        var verdict = Verdict(stock);
        var before = verdict.State;
        var changed = VerdictRevision.Revise(verdict, _opinions.GetValueOrDefault(stock.Id)?.Values ?? Enumerable.Empty<ShariahOpinion>(), _now, keepsState: verdict.IsManual);
        if (verdict.State != before) _withNewState.Add(stock.Id);
        return changed;
    }
}
