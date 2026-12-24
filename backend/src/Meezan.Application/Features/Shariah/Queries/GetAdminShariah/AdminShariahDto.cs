using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Queries.GetAdminShariah;

public sealed record AdminShariahDto(
    ShariahState State, IReadOnlyList<string> DecidedBy, bool IsManual, bool HasBoard, bool? ActivityOk, string? ActivityAr, string? ActivityEn, decimal? ProhibitedIncomePct, decimal? InterestDebtPct,
    decimal? MusaffaRatePct, decimal? SpRatePct, decimal? AaoifiIncomePerShare, decimal? FaisalRatePct, DateTime? DecidedAt, IReadOnlyList<AdminOpinionDto> Opinions);
