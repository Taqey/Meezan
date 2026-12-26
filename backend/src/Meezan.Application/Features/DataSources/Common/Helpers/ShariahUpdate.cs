using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Application.Features.Shariah.Common.Helpers;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Services.Shariah;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class ShariahUpdate
{
    /// <summary>Returns a skip reason for stocks permanently excluded from Shariah ratio scraping (own Shariah supervisory board or inherently non-compliant core activity).</summary>
    public static string? ExclusionReason(ShariahBook book, Stock stock)
    {
        var existing = book.ExistingVerdict(stock);
        if (ShariahBoards.Has(stock.Ticker) || existing?.HasBoard == true)
            return "excluded (has own Shariah supervisory board).";
        if (existing?.ActivityOk == false)
            return "excluded (non-compliant core activity).";
        return null;
    }

    /// <summary>Updates core activity compliance and pure financial ratios only. Third-party opinions and PDF links are never written from the feed.</summary>
    public static void Apply(ShariahBook book, Stock stock, SourceShariah source, DateTime now)
    {
        if (ExclusionReason(book, stock) is not null) return;

        var verdict = book.Verdict(stock);
        if (!verdict.IsManual)
        {
            if (source.ActivityOk == false)
            {
                (verdict.ActivityOk, verdict.ActivityAr, verdict.ActivityEn) = (false, source.ActivityAr, source.ActivityEn);
            }
            else
            {
                UseRatios(verdict, source);
            }
        }

        book.Revise(stock);
    }

    private static void UseRatios(ShariahVerdict verdict, SourceShariah source)
    {
        (verdict.ActivityOk, verdict.ActivityAr, verdict.ActivityEn) = (source.ActivityOk, source.ActivityAr, source.ActivityEn);
        (verdict.ProhibitedIncomePct, verdict.InterestDebtPct) = (source.ProhibitedIncomePct, source.InterestDebtPct);
        (verdict.MusaffaRatePct, verdict.SpRatePct, verdict.AaoifiIncomePerShare) = (source.MusaffaRatePct, source.ProhibitedIncomePct, source.AaoifiIncomePerShare);
    }
}
