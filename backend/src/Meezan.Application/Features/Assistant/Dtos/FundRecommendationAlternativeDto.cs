using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Assistant.Dtos;

public sealed record FundRecommendationAlternativeDto(
    int Rank,
    FundListItemDto Fund,
    decimal? YtdReturnPct,
    decimal? OneYearReturnPct,
    string LongTermLabelAr,
    decimal? LongTermReturnPct,
    bool IsNewFund,
    decimal FairScore,
    string? ShariahReviewNote);
