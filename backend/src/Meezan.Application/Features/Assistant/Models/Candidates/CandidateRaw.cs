using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Assistant.Models.Candidates;

public sealed record CandidateRaw(
    FundListItemDto Fund,
    List<FundPriceHistory> History,
    DateTime? EarliestDate,
    DateTime? LatestDate,
    decimal? LatestPrice,
    decimal? YtdReturnPct,
    decimal? OneYearReturnPct,
    decimal? ThreeYearReturnPct,
    decimal? SinceInceptionReturnPct,
    int AgeDays);
