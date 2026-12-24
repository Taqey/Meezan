using Meezan.Application.Features.Shariah.Common.Dtos;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Common.Helpers;

public static class VerdictMapping
{
    public static ShariahVerdict New(int stockId, DateTime now) => new() { StockId = stockId, State = ShariahState.Unknown, DecidedAt = now };

    public static void Apply(this SaveVerdictBody body, ShariahVerdict verdict, DateTime now)
    {
        (verdict.IsManual, verdict.HasBoard, verdict.ActivityOk) = (true, body.HasBoard, body.ActivityOk);
        (verdict.ActivityAr, verdict.ActivityEn) = (Clean(body.ActivityAr), Clean(body.ActivityEn));
        (verdict.ProhibitedIncomePct, verdict.InterestDebtPct) = (body.ProhibitedIncomePct, body.InterestDebtPct);
        (verdict.MusaffaRatePct, verdict.SpRatePct, verdict.AaoifiIncomePerShare, verdict.FaisalRatePct) = (body.MusaffaRatePct, body.SpRatePct, body.AaoifiIncomePerShare, body.FaisalRatePct);
        if (body.State is not { } state) return;
        (verdict.State, verdict.DecidedBy, verdict.DecidedAt) = (state, [], now);
    }

    public static object ToAudit(this ShariahVerdict verdict) => new
    {
        verdict.State,
        verdict.DecidedBy,
        verdict.IsManual,
        verdict.HasBoard,
        verdict.ActivityOk,
        verdict.ProhibitedIncomePct,
        verdict.InterestDebtPct,
        verdict.MusaffaRatePct,
        verdict.SpRatePct,
        verdict.AaoifiIncomePerShare,
        verdict.FaisalRatePct
    };

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
