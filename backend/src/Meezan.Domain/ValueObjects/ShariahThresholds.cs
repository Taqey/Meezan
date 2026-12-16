using Meezan.Domain.Primitives;

namespace Meezan.Domain.ValueObjects;

/// <summary>
/// Encapsulates standard Shariah financial screening thresholds (percentage ratios).
/// </summary>
public sealed class ShariahThresholds : ValueObject
{
    public static readonly ShariahThresholds AaoifiStandard = new(
        maxInterestBearingDebtPct: 30m,
        maxInterestBearingDepositsPct: 30m,
        maxNonCompliantRevenuePct: 5m);

    public decimal MaxInterestBearingDebtPct { get; }
    public decimal MaxInterestBearingDepositsPct { get; }
    public decimal MaxNonCompliantRevenuePct { get; }

    public ShariahThresholds(
        decimal maxInterestBearingDebtPct,
        decimal maxInterestBearingDepositsPct,
        decimal maxNonCompliantRevenuePct)
    {
        if (maxInterestBearingDebtPct is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxInterestBearingDebtPct));
        if (maxInterestBearingDepositsPct is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxInterestBearingDepositsPct));
        if (maxNonCompliantRevenuePct is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxNonCompliantRevenuePct));

        MaxInterestBearingDebtPct = maxInterestBearingDebtPct;
        MaxInterestBearingDepositsPct = maxInterestBearingDepositsPct;
        MaxNonCompliantRevenuePct = maxNonCompliantRevenuePct;
    }

    public bool IsCompliant(decimal? debtPct, decimal? depositsPct, decimal? nonCompliantRevenuePct)
    {
        if (debtPct.HasValue && debtPct.Value > MaxInterestBearingDebtPct) return false;
        if (depositsPct.HasValue && depositsPct.Value > MaxInterestBearingDepositsPct) return false;
        if (nonCompliantRevenuePct.HasValue && nonCompliantRevenuePct.Value > MaxNonCompliantRevenuePct) return false;
        return debtPct.HasValue || depositsPct.HasValue || nonCompliantRevenuePct.HasValue;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return MaxInterestBearingDebtPct;
        yield return MaxInterestBearingDepositsPct;
        yield return MaxNonCompliantRevenuePct;
    }
}
