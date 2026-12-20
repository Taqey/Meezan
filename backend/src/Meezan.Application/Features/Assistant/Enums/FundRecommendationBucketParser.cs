namespace Meezan.Application.Features.Assistant.Enums;

public static class FundRecommendationBucketParser
{
    public static FundRecommendationBucket Parse(string bucket) =>
        bucket.Trim().ToLowerInvariant() switch
        {
            "fi" => FundRecommendationBucket.FixedIncome,
            "capital_preservation" => FundRecommendationBucket.CapitalPreservation,
            "balanced" => FundRecommendationBucket.Balanced,
            "gold" => FundRecommendationBucket.Gold,
            "core" => FundRecommendationBucket.Core,
            "sat" => FundRecommendationBucket.Satellite,
            _ => FundRecommendationBucket.Other
        };
}
