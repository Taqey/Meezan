using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Assistant.Dtos;

public sealed record FundRecommendationDto(
    string Bucket,
    FundListItemDto Fund,
    FundListItemDto? Alternative,
    decimal? YtdReturnPct,
    string LongTermLabelAr,
    decimal? LongTermReturnPct,
    bool IsNewFund,
    decimal FairScore,
    decimal? AltYtdReturnPct,
    List<FundRecommendationAlternativeDto> Alternatives,
    string ReasonAr,
    string? ShariahReviewNote);
