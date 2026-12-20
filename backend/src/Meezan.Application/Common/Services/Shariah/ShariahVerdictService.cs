using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Common.Services.Shariah;

/// <summary>
/// Public facade for the shared Shariah verdict engine.
/// Delegates to <see cref="ShariahRatioEvaluator"/>, <see cref="ShariahCriteriaSerializer"/>,
/// and <see cref="ShariahOpinionAggregator"/>.
/// </summary>
public static class ShariahVerdictService
{
    public const decimal ScholarsDebtMax = ShariahRatioEvaluator.ScholarsDebtMax;

    public static (decimal? revenue, decimal? debt) EffectiveRatios(
        StockShariahMetrics? metrics,
        decimal? compliancePctFallback = null)
        => ShariahRatioEvaluator.EffectiveRatios(metrics, compliancePctFallback);

    public static VerdictResult Compute(
        decimal? revenue,
        decimal? debt,
        decimal? investments = null,
        decimal? cash = null,
        bool? activityCompliant = null)
        => ShariahRatioEvaluator.Compute(revenue, debt, investments, cash, activityCompliant);

    public static VerdictResult ComputeForStock(StockShariahMetrics? metrics, ShariahCompliance? compliance)
        => ShariahRatioEvaluator.ComputeForStock(metrics, compliance);

    public static string Serialize(VerdictResult r)
        => ShariahCriteriaSerializer.Serialize(r);

    public static StoredDetails? Deserialize(string? json)
        => ShariahCriteriaSerializer.Deserialize(json);

    public static bool TryApplyHalal(ShariahCompliance compliance, VerdictResult verdict, ILogger? logger = null)
        => ShariahCriteriaSerializer.TryApplyHalal(compliance, verdict, logger);

    public static (ShariahStatus? Status, string Source) ComputeOverall(
        ShariahStatus? halalStatus,
        bool halalViaScholars,
        IEnumerable<string?> otherOpinionStatuses,
        bool isShariahIndexMember,
        bool? activityCompliant,
        ShariahStatus? storedOverall,
        bool hasStoredRow)
        => ShariahOpinionAggregator.ComputeOverall(
            halalStatus, halalViaScholars, otherOpinionStatuses, isShariahIndexMember,
            activityCompliant, storedOverall, hasStoredRow);

    public static bool ApplyOverall(
        ShariahCompliance compliance,
        bool? activityCompliant,
        IEnumerable<ShariahSourceOpinion>? opinions,
        bool isShariahIndexMember,
        ILogger? logger = null)
        => ShariahOpinionAggregator.ApplyOverall(compliance, activityCompliant, opinions, isShariahIndexMember, logger);

    public static bool HalalInputsChanged(
        decimal? oldRevenue, decimal? oldDebt, bool? oldActivity,
        decimal? newRevenue, decimal? newDebt, bool? newActivity)
        => ShariahOpinionAggregator.HalalInputsChanged(oldRevenue, oldDebt, oldActivity, newRevenue, newDebt, newActivity);

    public static bool OpinionInputsChanged(
        IReadOnlyDictionary<ShariahSourceKey, (string? Status, decimal? Percentage)> before,
        IReadOnlyDictionary<ShariahSourceKey, (string? Status, decimal? Percentage)> after)
        => ShariahOpinionAggregator.OpinionInputsChanged(before, after);

    public static bool IsDoubtfulLike(string? status)
        => ShariahOpinionAggregator.IsDoubtfulLike(status);

    public static string? SanitizeOpinionStatus(string? status)
        => ShariahOpinionAggregator.SanitizeOpinionStatus(status);
}
