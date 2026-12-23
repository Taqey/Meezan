using Meezan.Domain.Market;

namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminShariahDto(
    ShariahState State, IReadOnlyList<string> DecidedBy, bool IsManual, bool HasBoard, bool? ActivityOk, string? ActivityAr, string? ActivityEn, decimal? ProhibitedIncomePct, decimal? InterestDebtPct,
    decimal? MusaffaRatePct, decimal? SpRatePct, decimal? AaoifiIncomePerShare, decimal? FaisalRatePct, DateTime? DecidedAt, IReadOnlyList<AdminOpinionDto> Opinions);
