using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Queries.GetStockShariah;

public sealed record ShariahReportDto(
    ShariahState State,
    IReadOnlyList<string> DecidedBy,
    bool HasBoard,
    IReadOnlyList<ShariahStandardDto> Standards,
    IReadOnlyList<ShariahOpinionDto> Opinions,
    bool? ActivityOk = null,
    decimal? ProhibitedIncome = null,
    decimal? InterestDebt = null,
    decimal? PurificationPerShare = null);
