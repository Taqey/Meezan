using Meezan.Application.Common.Services.Text;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Indices.Services;

/// <summary>
/// In-memory lookup for existing and newly added stocks during an index file upload,
/// supporting case-insensitive ticker matching and normalized Arabic name fallback.
/// </summary>
public sealed class IndexStockLookup
{
    private readonly Dictionary<string, Stock> _existingByTicker = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Stock> _existingByNormalizedAr = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Stock> _inSessionByTicker = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Stock> _inSessionByNormalizedAr = new(StringComparer.Ordinal);

    public IndexStockLookup(IEnumerable<Stock> existingStocks)
    {
        foreach (var stock in existingStocks)
        {
            if (!string.IsNullOrWhiteSpace(stock.Ticker) && !_existingByTicker.ContainsKey(stock.Ticker.Trim()))
                _existingByTicker[stock.Ticker.Trim()] = stock;

            var key = ArabicTextNormalizer.Normalize(stock.NameAr);
            if (!string.IsNullOrEmpty(key) && !_existingByNormalizedAr.ContainsKey(key))
                _existingByNormalizedAr[key] = stock;
        }
    }

    public Stock? FindExistingByTicker(string? ticker)
    {
        if (string.IsNullOrWhiteSpace(ticker))
            return null;

        var normalized = ticker.Trim();
        if (_inSessionByTicker.TryGetValue(normalized, out var inSession))
            return inSession;

        return _existingByTicker.TryGetValue(normalized, out var existing) ? existing : null;
    }

    public bool TryResolveByArabicName(string? nameAr, out Stock? inSessionStock, out string? dbTicker)
    {
        inSessionStock = null;
        dbTicker = null;

        if (string.IsNullOrWhiteSpace(nameAr))
            return false;

        var normKey = ArabicTextNormalizer.Normalize(nameAr);
        if (string.IsNullOrEmpty(normKey))
            return false;

        if (_inSessionByNormalizedAr.TryGetValue(normKey, out var inSession))
        {
            inSessionStock = inSession;
            return true;
        }

        if (_existingByNormalizedAr.TryGetValue(normKey, out var dbStock))
        {
            dbTicker = dbStock.Ticker;
            return true;
        }

        return false;
    }

    public void RegisterNew(Stock stock)
    {
        if (!string.IsNullOrWhiteSpace(stock.Ticker) && !_inSessionByTicker.ContainsKey(stock.Ticker.Trim()))
            _inSessionByTicker[stock.Ticker.Trim()] = stock;

        var normNew = ArabicTextNormalizer.Normalize(stock.NameAr);
        if (!string.IsNullOrEmpty(normNew) && !_inSessionByNormalizedAr.ContainsKey(normNew))
            _inSessionByNormalizedAr[normNew] = stock;
    }
}
