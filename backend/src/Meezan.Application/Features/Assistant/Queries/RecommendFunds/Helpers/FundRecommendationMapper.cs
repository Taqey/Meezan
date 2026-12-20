using Meezan.Application.Features.Assistant.Dtos;
using Meezan.Application.Features.Assistant.Enums;
using Meezan.Application.Features.Assistant.Models.Buckets;
using Meezan.Application.Features.Assistant.Models.Shariah;

namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;

public static class FundRecommendationMapper
{
    public static FundRecommendationDto Map(string bucket, bool halalOnly, BucketPickResult pick)
    {
        var primary = pick.Primary!;
        var firstAlt = pick.Alternatives.FirstOrDefault();
        var isSatellite = FundRecommendationBucketParser.Parse(bucket) == FundRecommendationBucket.Satellite;

        var alternatives = pick.Alternatives.Select((alt, idx) => new FundRecommendationAlternativeDto(
            Rank: idx + 2,
            Fund: alt.Raw.Fund,
            YtdReturnPct: alt.Raw.YtdReturnPct,
            OneYearReturnPct: alt.Raw.OneYearReturnPct,
            LongTermLabelAr: alt.LongTermLabelAr,
            LongTermReturnPct: alt.LongTermReturnPct,
            IsNewFund: alt.IsNewFund,
            FairScore: Math.Round(alt.FairScore, 1),
            ShariahReviewNote: isSatellite && halalOnly && !alt.Raw.Fund.IsIslamic
                ? FundShariahReviewNotes.SectorShariahReviewNote
                : null)).ToList();

        return new FundRecommendationDto(
            Bucket: bucket,
            Fund: primary.Raw.Fund,
            Alternative: firstAlt?.Raw.Fund,
            YtdReturnPct: primary.Raw.YtdReturnPct,
            LongTermLabelAr: primary.LongTermLabelAr,
            LongTermReturnPct: primary.LongTermReturnPct,
            IsNewFund: primary.IsNewFund,
            FairScore: Math.Round(primary.FairScore, 1),
            AltYtdReturnPct: firstAlt?.Raw.YtdReturnPct,
            Alternatives: alternatives,
            ReasonAr: pick.ReasonAr,
            ShariahReviewNote: pick.ShariahReviewNote);
    }
}
