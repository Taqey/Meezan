namespace Meezan.Domain.Services.DecisionTools;

/// <summary>The two last amounts are what the other opinion gives, present only when it changes the amount.</summary>
public sealed record ZakatResult(
    decimal Nisab,
    decimal Deducted,
    bool IsDue,
    decimal Amount,
    decimal? ShortOfNisab = null,
    decimal? AmountWithoutDeduction = null,
    decimal? AmountDeductingAll = null);
