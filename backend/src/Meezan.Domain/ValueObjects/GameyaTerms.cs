namespace Meezan.Domain.ValueObjects;

/// <summary>When a gam'eya started and when its payout comes.</summary>
public sealed record GameyaTerms(DateOnly StartMonth, decimal Payout, DateOnly PayoutMonth);
