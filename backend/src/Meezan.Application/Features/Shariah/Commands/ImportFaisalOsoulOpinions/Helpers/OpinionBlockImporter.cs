using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Shariah.Commands.ImportFaisalOsoulOpinions.Helpers;

public static class OpinionBlockImporter
{
    public static async Task<ImportSourceOpinionsResult> ImportBlockAsync(
        IShariahSourceOpinionRepository opinionRepository,
        ShariahSourceKey key,
        string sourceLabel,
        FaisalOsoulSourceBlock block,
        Dictionary<string, Stock> byTicker,
        DateTime now,
        string? pdfUrl,
        HashSet<int> affectedStockIds,
        CancellationToken cancellationToken)
    {
        DateTime? reportDate = DateTime.TryParse(block.ReportDate, out var parsed) ? parsed : null;

        var compliant = Normalized(block.Compliant);
        var nonCompliant = Normalized(block.NonCompliant);
        var boardListed = Normalized(block.HasShariahBoard);

        var conflicts = compliant.Intersect(nonCompliant).OrderBy(t => t, StringComparer.Ordinal).ToList();
        compliant.ExceptWith(conflicts);
        nonCompliant.ExceptWith(conflicts);

        var verdicts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var t in compliant) verdicts[t] = "compliant";
        foreach (var t in nonCompliant) verdicts[t] = "non_compliant";

        foreach (var t in boardListed) verdicts.Remove(t);

        var note = $"استيراد يدوي من تقرير {sourceLabel}" +
                   (reportDate.HasValue ? $" المؤرخ {reportDate:yyyy-MM-dd}" : string.Empty) + ".";

        var existingRows = await opinionRepository.GetBySourceKeyAsync(key, cancellationToken);
        var rowByTicker = new Dictionary<string, ShariahSourceOpinion>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in existingRows)
        {
            var ticker = row.Stock?.Ticker?.Trim();
            if (!string.IsNullOrEmpty(ticker) && !rowByTicker.ContainsKey(ticker))
            {
                rowByTicker[ticker] = row;
            }
        }

        int inserted = 0;
        int updated = 0;
        var unknown = new List<string>();

        foreach (var (ticker, status) in verdicts)
        {
            if (!byTicker.TryGetValue(ticker, out var stock))
            {
                unknown.Add(ticker);
                continue;
            }

            if (rowByTicker.TryGetValue(ticker, out var row))
            {
                row.Status = status;
                row.Percentage = null;
                row.Note = note;
                row.PdfUrl = pdfUrl;
                row.SourceLastUpdated = reportDate;
                row.FetchedAt = now;
                row.ExtraData = null;
                opinionRepository.Update(row);
                updated++;
                affectedStockIds.Add(stock.Id);
            }
            else
            {
                await opinionRepository.AddAsync(new ShariahSourceOpinion
                {
                    StockId = stock.Id,
                    SourceKey = key,
                    Status = status,
                    Percentage = null,
                    Note = note,
                    PdfUrl = pdfUrl,
                    SourceLastUpdated = reportDate,
                    FetchedAt = now
                }, cancellationToken);
                inserted++;
                affectedStockIds.Add(stock.Id);
            }
        }

        var stale = existingRows
            .Where(r =>
            {
                var ticker = r.Stock?.Ticker?.Trim();
                return string.IsNullOrEmpty(ticker) || !verdicts.ContainsKey(ticker);
            })
            .ToList();

        if (stale.Count > 0)
        {
            foreach (var r in stale) affectedStockIds.Add(r.StockId);
            opinionRepository.RemoveRange(stale);
        }

        return new ImportSourceOpinionsResult(
            key.ToString(),
            reportDate?.ToString("yyyy-MM-dd"),
            inserted,
            updated,
            stale.Count,
            boardListed.Count,
            unknown.OrderBy(t => t, StringComparer.Ordinal).ToList(),
            conflicts);
    }

    private static HashSet<string> Normalized(IEnumerable<string>? tickers)
        => new(
            (tickers ?? Enumerable.Empty<string>())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToUpperInvariant()),
            StringComparer.OrdinalIgnoreCase);
}
