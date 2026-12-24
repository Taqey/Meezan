namespace Meezan.Migrate.Old;

/// <summary>The values in force: the hand-made one where there is one, the feed's otherwise.</summary>
public sealed record OldShariahOverride(
    string Ticker, bool? ActivityOk, string? ActivityAr, string? ActivityEn, decimal? ProhibitedIncomePct, decimal? InterestDebtPct, decimal? MusaffaRatePct, decimal? SpRatePct, decimal? AaoifiIncomePerShare);
