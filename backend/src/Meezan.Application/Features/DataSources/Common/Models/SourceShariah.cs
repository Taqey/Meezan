namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record SourceShariah(
    string Ticker, bool? ActivityOk, string? ActivityAr, string? ActivityEn, decimal? ProhibitedIncomePct, decimal? InterestDebtPct,
    decimal? MusaffaRatePct, decimal? AaoifiIncomePerShare, IReadOnlyList<SourceOpinion> Opinions);
