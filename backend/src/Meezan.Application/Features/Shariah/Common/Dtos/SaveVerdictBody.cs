using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Common.Dtos;

/// <summary>
/// Values set by hand; the feed no longer changes them. Without a state the verdict is decided by the usual rule.
/// </summary>
public sealed record SaveVerdictBody(
    ShariahState? State = null, bool HasBoard = false, bool? ActivityOk = null, string? ActivityAr = null, string? ActivityEn = null, decimal? ProhibitedIncomePct = null, decimal? InterestDebtPct = null,
    decimal? MusaffaRatePct = null, decimal? SpRatePct = null, decimal? AaoifiIncomePerShare = null, decimal? FaisalRatePct = null);
