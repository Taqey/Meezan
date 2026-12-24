using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Shariah.Common.Dtos;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Common.Helpers;

/// <summary>Makes one source's opinions exactly those of its published list.</summary>
public static class PublishedList
{
    public static PublishedListResult Apply(ShariahBook book, string source, ImportOpinionsBody body, DateTime now)
    {
        var (saved, unknown) = (new List<Stock>(), new List<string>());
        foreach (var (ticker, state) in body.Compliant.Select(x => (x, OpinionState.Compliant)).Concat(body.NonCompliant.Select(x => (x, OpinionState.NonCompliant))))
        {
            if (book.Find(ticker) is not { } stock)
            {
                unknown.Add(ticker);
                continue;
            }

            var opinion = book.Opinion(stock, source);
            (opinion.State, opinion.Percentage, opinion.Note) = (state, null, null);
            (opinion.SourceUpdatedOn, opinion.FetchedAt) = (body.ReportedOn, now);
            saved.Add(stock);
        }

        // Without one match the file is probably wrong, so nothing is removed.
        var removed = saved.Count == 0 ? [] : book.Stocks.Except(saved).Where(x => book.RemoveOpinion(x, source)).ToList();
        var touched = saved.Concat(removed).ToList();
        var changed = touched.Count(book.Revise);
        return new(new(saved.Count, removed.Count, changed, [.. unknown.Take(AdminRules.MaxTickers)]), [.. touched.Select(x => x.Ticker)]);
    }
}
