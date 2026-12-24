namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public sealed record SourceShariah(
    string Ticker, bool? ActivityOk, string? ActivityAr, string? ActivityEn, decimal? ProhibitedIncomePct, decimal? InterestDebtPct,
    decimal? MusaffaRatePct, decimal? AaoifiIncomePerShare, IReadOnlyList<SourceOpinion> Opinions);
