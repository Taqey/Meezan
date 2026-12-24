using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Application.Features.Shariah.Common.Helpers;
using Meezan.Domain.Constants;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Services.Shariah;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class ShariahUpdate
{
    /// <summary>Opinions always follow the feed. Ratios do too, unless a person or the company's own board set them.</summary>
    public static void Apply(ShariahBook book, Stock stock, SourceShariah source, DateTime now)
    {
        foreach (var said in source.Opinions.Where(x => !ShariahSources.WithReports.Contains(x.Source)))
        {
            var opinion = book.Opinion(stock, said.Source);
            (opinion.State, opinion.Percentage, opinion.Note) = (said.State, said.Percentage, said.Note);
            (opinion.DocumentUrl, opinion.SourceUpdatedOn, opinion.FetchedAt) = (said.DocumentUrl, said.UpdatedOn, now);
        }

        var verdict = book.Verdict(stock);
        verdict.HasBoard |= ShariahBoards.Has(stock.Ticker) || source.Opinions.Any(x => ShariahBoardDetector.IsBoardNote(x.Note));
        if (!verdict.IsManual && !verdict.HasBoard) UseRatios(verdict, source);
        book.Revise(stock);
    }

    private static void UseRatios(ShariahVerdict verdict, SourceShariah source)
    {
        (verdict.ActivityOk, verdict.ActivityAr, verdict.ActivityEn) = (source.ActivityOk, source.ActivityAr, source.ActivityEn);
        (verdict.ProhibitedIncomePct, verdict.InterestDebtPct) = (source.ProhibitedIncomePct, source.InterestDebtPct);
        (verdict.MusaffaRatePct, verdict.SpRatePct, verdict.AaoifiIncomePerShare) = (source.MusaffaRatePct, source.ProhibitedIncomePct, source.AaoifiIncomePerShare);
    }
}
