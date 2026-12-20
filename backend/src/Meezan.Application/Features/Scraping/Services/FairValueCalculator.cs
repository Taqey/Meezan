using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Public facade for pure, unit-testable fair-value calculations.
/// Delegates to <see cref="GrahamFairValueModel"/>, <see cref="RelativeValuationModels"/>,
/// and <see cref="FairValueAggregator"/>.
/// </summary>
public static class FairValueCalculator
{
    public const double MaxValidPeRatio = RelativeValuationModels.MaxValidPeRatio;
    public const double MaxValidPbRatio = RelativeValuationModels.MaxValidPbRatio;

    public static (decimal? DiffAbs, decimal? DiffPct, PriceComparison Comparison) ComputePremium(
        decimal? fairValue,
        decimal? currentPrice)
        => FairValueAggregator.ComputePremium(fairValue, currentPrice);

    public static Dictionary<int, SectorMedians> ComputeSectorMedians(
        IReadOnlyList<SectorPeerData> peerData)
        => RelativeValuationModels.ComputeSectorMedians(peerData);

    public static List<(string Name, decimal Value)> BuildMethodEstimates(
        ScrapedMarketDataValues v,
        SectorMedians? sectorMedians,
        int? stockSectorId)
        => RelativeValuationModels.BuildMethodEstimates(v, sectorMedians, stockSectorId);

    public static FairValueResult ComputeGrahamOnly(
        ScrapedMarketDataValues v,
        decimal? currentPrice)
        => GrahamFairValueModel.ComputeGrahamOnly(v, currentPrice);

    public static List<FairValueMethodResult> ComputeIndividualMethods(
        ScrapedMarketDataValues v,
        SectorMedians? sectorMedians,
        int? stockSectorId)
        => RelativeValuationModels.ComputeIndividualMethods(v, sectorMedians, stockSectorId);

    public static FairValueResult Compute(
        List<(string Name, decimal Value)> estimates,
        decimal? currentPrice)
        => FairValueAggregator.Compute(estimates, currentPrice);
}
