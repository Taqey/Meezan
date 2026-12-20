using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Common.Services.Shariah;

/// <summary>
/// Evaluates quantitative Halal Bourse ratio verdicts against configured Shariah screening standards.
/// </summary>
public static class ShariahRatioEvaluator
{
    public const decimal ScholarsDebtMax = 50m;

    public static (decimal? revenue, decimal? debt) EffectiveRatios(
        StockShariahMetrics? metrics,
        decimal? compliancePctFallback = null)
    {
        if (metrics is null)
            return (compliancePctFallback, null);

        decimal? revenue = metrics.EffectiveHaramRevenuePercentage
            ?? metrics.SpHaramEarningPercentage
            ?? compliancePctFallback;
        decimal? debt = metrics.EffectiveLoansPercentage;
        return (revenue, debt);
    }

    public static VerdictResult Compute(
        decimal? revenue,
        decimal? debt,
        decimal? investments = null,
        decimal? cash = null,
        bool? activityCompliant = null)
    {
        if (activityCompliant == false)
        {
            var critA = BuildCriteria(revenue, debt, investments, cash);
            return new VerdictResult(
                ShariahStatus.NonCompliant, false, 0, 6,
                revenue, debt, investments, cash,
                MissingFor(revenue, debt), critA);
        }

        if (revenue == null || debt == null)
        {
            var crit = BuildCriteria(revenue, debt, investments, cash, markAllFailed: true);
            return new VerdictResult(
                ShariahStatus.Pending, false, 0, 6,
                revenue, debt, investments, cash,
                MissingFor(revenue, debt), crit);
        }

        var criteria = BuildCriteria(revenue, debt, investments, cash);
        var main = criteria.Take(5).ToList();

        var passingMain = main.Where(c => c.Passed).ToList();
        if (passingMain.Count > 0)
        {
            return new VerdictResult(
                ShariahStatus.Compliant, false,
                passingMain.Count + (ScholarsPasses(revenue, debt, investments, cash) ? 1 : 0), 6,
                revenue, debt, investments, cash,
                new List<string>(), criteria);
        }

        if (debt.Value <= ScholarsDebtMax && ExistsScholarsQualifyingStandard(revenue.Value, debt.Value, investments, cash))
        {
            criteria = BuildCriteria(revenue, debt, investments, cash, forceScholarsPass: true);
            return new VerdictResult(
                ShariahStatus.Compliant, true, 1, 6,
                revenue, debt, investments, cash,
                new List<string>(), criteria);
        }

        return new VerdictResult(
            ShariahStatus.NonCompliant, false, 0, 6,
            revenue, debt, investments, cash,
            new List<string>(), criteria);
    }

    public static VerdictResult ComputeForStock(StockShariahMetrics? metrics, ShariahCompliance? compliance)
    {
        var (rev, debt) = EffectiveRatios(metrics, compliance?.Pct);
        return Compute(rev, debt, null, null, metrics?.EffectiveCoreActivityCompliant);
    }

    private static List<string> MissingFor(decimal? revenue, decimal? debt)
    {
        var missing = new List<string>();
        if (debt == null) missing.Add("debt");
        if (revenue == null) missing.Add("revenue");
        return missing;
    }

    private static bool ExistsScholarsQualifyingStandard(
        decimal revenue, decimal debt, decimal? investments, decimal? cash)
    {
        foreach (var t in ShariahStandardsEvaluator.AllThresholds)
        {
            bool revOk = revenue <= t.ProhibitedRevenueMax;
            bool invOk = investments == null || investments.Value <= t.ProhibitedInvestmentsMax;
            bool cashOk = cash == null || cash.Value <= t.CashMax;
            bool debtFails = debt > t.DebtMax;
            if (revOk && invOk && cashOk && debtFails)
                return true;
        }
        return false;
    }

    private static bool ScholarsPasses(
        decimal? revenue, decimal? debt, decimal? investments, decimal? cash)
    {
        if (revenue == null || debt == null) return false;
        if (debt.Value > ScholarsDebtMax) return false;
        return ExistsScholarsQualifyingStandard(revenue.Value, debt.Value, investments, cash);
    }

    private static List<CriterionResult> BuildCriteria(
        decimal? revenue, decimal? debt, decimal? investments, decimal? cash,
        bool markAllFailed = false, bool forceScholarsPass = false)
    {
        var list = new List<CriterionResult>();
        var defs = new[]
        {
            ("egx33", "EGX 33", ShariahStandardsEvaluator.Egx33),
            ("dfm", "DFM", ShariahStandardsEvaluator.Dfm),
            ("aaoifi", "AAOIFI", ShariahStandardsEvaluator.Aaoifi),
            ("sp", "S&P Shariah", ShariahStandardsEvaluator.Sp),
            ("klsi", "KLSI", ShariahStandardsEvaluator.Klsi),
        };
        foreach (var (id, en, t) in defs)
        {
            var ratios = new List<RatioCheck>
            {
                Mk("prohibitedRevenue", revenue, t.ProhibitedRevenueMax),
                Mk("debt", debt, t.DebtMax),
                Mk("prohibitedInvestments", investments, t.ProhibitedInvestmentsMax),
                Mk("cash", cash, t.CashMax),
            };
            var available = ratios.Where(r => r.HasData).ToList();
            bool passed = !markAllFailed && available.Count > 0 && available.All(r => r.Passed);
            list.Add(new CriterionResult(id, en, passed, available.Count > 0, ratios));
        }

        bool scholarsHasData = debt != null;
        bool scholarsPass;
        if (markAllFailed) scholarsPass = false;
        else if (forceScholarsPass) scholarsPass = true;
        else scholarsPass = ScholarsPasses(revenue, debt, investments, cash);

        var scholarsRatios = new List<RatioCheck>
        {
            new("prohibitedRevenue", null, 0, false, false, "skipped"),
            new("debt", debt, ScholarsDebtMax, scholarsHasData,
                scholarsHasData && debt!.Value <= ScholarsDebtMax,
                !scholarsHasData ? "skipped" : (debt!.Value <= ScholarsDebtMax ? "pass" : "fail")),
            new("prohibitedInvestments", null, 0, false, false, "skipped"),
            new("cash", null, 0, false, false, "skipped"),
        };
        list.Add(new CriterionResult("scholars", "Individual Scholars", scholarsPass, scholarsHasData, scholarsRatios));
        return list;
    }

    private static RatioCheck Mk(string key, decimal? value, decimal max)
    {
        if (value == null) return new RatioCheck(key, null, max, false, false, "skipped");
        bool p = value.Value <= max;
        return new RatioCheck(key, value, max, true, p, p ? "pass" : "fail");
    }
}
