using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Common.Services.Shariah;

/// <summary>
/// Aggregates independent Shariah board opinions, EGX33 membership, and stored ratio verdicts
/// into the overall internal verdict, sanitizing doubtful-like values.
/// </summary>
public static class ShariahOpinionAggregator
{
    public static (ShariahStatus? Status, string Source) ComputeOverall(
        ShariahStatus? halalStatus,
        bool halalViaScholars,
        IEnumerable<string?> otherOpinionStatuses,
        bool isShariahIndexMember,
        bool? activityCompliant,
        ShariahStatus? storedOverall,
        bool hasStoredRow)
    {
        if (activityCompliant == false)
            return (ShariahStatus.NonCompliant, OverallSource.Activity);

        var sanitized = (otherOpinionStatuses ?? Enumerable.Empty<string?>())
            .Select(SanitizeOpinionStatus)
            .ToList();
        bool otherCompliant = sanitized.Any(s => s != null && s.ToUpperInvariant() == "COMPLIANT");
        bool refused = sanitized.Any(s => NormalizeOpinion(s) == "NONCOMPLIANT");
        bool unresolved = sanitized.Any(s => NormalizeOpinion(s) == "PENDING" || NormalizeOpinion(s) == "BLOCKED");
        bool halalInsufficient = halalStatus == ShariahStatus.Pending;

        if (otherCompliant)
            return (ShariahStatus.Compliant, halalInsufficient ? OverallSource.BoardsFallback : OverallSource.Boards);

        if (halalStatus == ShariahStatus.Compliant)
            return (ShariahStatus.Compliant, halalViaScholars ? OverallSource.HalalScholars : OverallSource.Halal);

        if (isShariahIndexMember)
            return (ShariahStatus.Compliant, halalInsufficient ? OverallSource.BoardsFallback : OverallSource.EGX33);

        if (halalStatus == ShariahStatus.NonCompliant)
            return (ShariahStatus.NonCompliant, OverallSource.HalalNonCompliant);

        if (!hasStoredRow && refused && !unresolved)
            return (ShariahStatus.NonCompliant, OverallSource.GapFill);

        if (halalInsufficient)
            return (ShariahStatus.Pending, OverallSource.Insufficient);

        if (storedOverall != null)
            return (storedOverall, OverallSource.Stored);

        return (null, OverallSource.Unknown);
    }

    public static bool ApplyOverall(
        ShariahCompliance compliance,
        bool? activityCompliant,
        IEnumerable<ShariahSourceOpinion>? opinions,
        bool isShariahIndexMember,
        ILogger? logger = null)
    {
        try
        {
            var others = (opinions ?? Enumerable.Empty<ShariahSourceOpinion>())
                .Where(o => o.SourceKey != ShariahSourceKey.HalalBourse)
                .Select(o => o.Status);
            var (status, source) = ComputeOverall(
                compliance.HalalStatus,
                compliance.ViaScholarsOnly,
                others,
                isShariahIndexMember,
                activityCompliant,
                compliance.Status,
                hasStoredRow: true);
            bool changed = compliance.Status != status || compliance.VerdictSource != source;
            if (status.HasValue) compliance.Status = status.Value;
            compliance.VerdictSource = source;
            compliance.UpdatedAt = DateTime.UtcNow;
            return changed;
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Overall verdict recompute failed for stock {StockId}; keeping previous stored value.", compliance.StockId);
            return false;
        }
    }

    public static bool HalalInputsChanged(
        decimal? oldRevenue, decimal? oldDebt, bool? oldActivity,
        decimal? newRevenue, decimal? newDebt, bool? newActivity)
        => oldRevenue != newRevenue || oldDebt != newDebt || oldActivity != newActivity;

    public static bool OpinionInputsChanged(
        IReadOnlyDictionary<ShariahSourceKey, (string? Status, decimal? Percentage)> before,
        IReadOnlyDictionary<ShariahSourceKey, (string? Status, decimal? Percentage)> after)
    {
        var keys = before.Keys.Concat(after.Keys)
            .Where(k => k != ShariahSourceKey.HalalBourse)
            .Distinct()
            .ToList();
        foreach (var k in keys)
        {
            before.TryGetValue(k, out var b);
            after.TryGetValue(k, out var a);
            if (SanitizeOpinionStatus(b.Status) != SanitizeOpinionStatus(a.Status)) return true;
            if (b.Percentage != a.Percentage) return true;
        }
        return false;
    }

    public static bool IsDoubtfulLike(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return false;
        var s = status.Trim();
        if (s.Contains("مشكوك")) return true;
        var n = s.ToUpperInvariant().Replace("-", "").Replace("_", "").Replace(" ", "");
        return n == "DOUBTFUL";
    }

    public static string? SanitizeOpinionStatus(string? status)
        => IsDoubtfulLike(status) ? null : status;

    private static string NormalizeOpinion(string? status)
        => (status ?? string.Empty).Trim().ToUpperInvariant()
            .Replace("-", string.Empty).Replace("_", string.Empty).Replace(" ", string.Empty);
}
