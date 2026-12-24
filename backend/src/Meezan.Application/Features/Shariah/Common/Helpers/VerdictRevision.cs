using Meezan.Application.Common.Events;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Services.Shariah;

namespace Meezan.Application.Features.Shariah.Common.Helpers;

/// <summary>Decides a stock's verdict again from its opinions and ratios.</summary>
public static class VerdictRevision
{
    /// <summary>True when the state or who decided it changed. A state set by hand never changes here.</summary>
    public static bool Revise(ShariahVerdict verdict, IEnumerable<ShariahOpinion> opinions, DateTime now, bool keepsState = false)
    {
        if (keepsState) return false;
        var decision = ShariahDecision.Decide([.. opinions.Select(x => new ShariahView(x.Source, x.State))], [.. Standards(verdict).Select(x => new ShariahView(x.Standard.Key, x.Result))], verdict.ActivityOk, verdict.HasBoard);
        if (verdict.State == decision.State && verdict.DecidedBy.SequenceEqual(decision.DecidedBy)) return false;
        (verdict.State, verdict.DecidedBy, verdict.DecidedAt) = (decision.State, [.. decision.DecidedBy], now);
        return true;
    }

    public static ShariahReportChanged ToReport(string ticker, ShariahVerdict verdict, DateOnly today) => new(ticker, today, [.. Standards(verdict).Select(x => new ShariahStandardLine(
        x.Standard.Key, x.Result switch { OpinionState.Compliant => "pass", OpinionState.NonCompliant => "fail", _ => "noData" },
        x.Standard.MaxIncome, x.Standard.MaxDebt, verdict.ProhibitedIncomePct, verdict.InterestDebtPct))]);

    private static IReadOnlyList<ShariahStandardCheck> Standards(ShariahVerdict verdict) => ShariahStandards.Check(verdict.ProhibitedIncomePct, verdict.InterestDebtPct);
}
