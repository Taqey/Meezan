namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Sector-peer median computation and relative fair-value method estimators.
/// </summary>
public static class RelativeValuationModels
{
    public const double MaxValidPeRatio = 100.0;
    public const double MaxValidPbRatio = 20.0;

    public static Dictionary<int, SectorMedians> ComputeSectorMedians(
        IReadOnlyList<SectorPeerData> peerData)
    {
        var result = new Dictionary<int, SectorMedians>();
        var bySector = peerData
            .Where(p => p.SectorId.HasValue)
            .GroupBy(p => p.SectorId!.Value)
            .ToList();

        foreach (var sectorGroup in bySector)
        {
            var peers = sectorGroup.ToList();
            result[sectorGroup.Key] = new SectorMedians(
                PeValues: peers
                    .Where(p => p.PeRatio.HasValue
                                && p.PeRatio.Value > 0
                                && (double)p.PeRatio.Value <= MaxValidPeRatio)
                    .Select(p => (double)p.PeRatio!.Value)
                    .ToList(),
                PbValues: peers
                    .Where(p => p.PbRatio.HasValue
                                && p.PbRatio.Value > 0
                                && (double)p.PbRatio.Value <= MaxValidPbRatio)
                    .Select(p => (double)p.PbRatio!.Value)
                    .ToList(),
                Peers: peers);
        }

        return result;
    }

    public static List<(string Name, decimal Value)> BuildMethodEstimates(
        ScrapedMarketDataValues v,
        SectorMedians? sectorMedians,
        int? stockSectorId)
    {
        var estimates = new List<(string Name, decimal Value)>();

        var grahamValue = GrahamFairValueModel.ComputeValue(v.Eps, v.BookValue);
        if (grahamValue.HasValue)
            estimates.Add(("Graham", grahamValue.Value));

        if (sectorMedians is not null && stockSectorId.HasValue)
        {
            var medianPe = SectorPeerMedianCalculator.ComputeMedianExcludingSelf(
                sectorMedians.PeValues,
                v.PeRatio.HasValue && v.PeRatio.Value > 0 && (double)v.PeRatio.Value <= MaxValidPeRatio
                    ? (double?)v.PeRatio.Value
                    : null);

            if (medianPe.HasValue && v.Eps.HasValue && v.Eps.Value > 0)
                estimates.Add(("SectorPE×EPS", (decimal)medianPe.Value * v.Eps.Value));

            var medianPb = SectorPeerMedianCalculator.ComputeMedianExcludingSelf(
                sectorMedians.PbValues,
                v.PbRatio.HasValue && v.PbRatio.Value > 0 && (double)v.PbRatio.Value <= MaxValidPbRatio
                    ? (double?)v.PbRatio.Value
                    : null);

            if (medianPb.HasValue && v.BookValue.HasValue && v.BookValue.Value > 0)
                estimates.Add(("SectorPB×BV", (decimal)medianPb.Value * v.BookValue.Value));
        }

        if (v.BookValue.HasValue && v.BookValue.Value > 0)
            estimates.Add(("BookValue", v.BookValue.Value));

        return estimates;
    }

    public static List<FairValueMethodResult> ComputeIndividualMethods(
        ScrapedMarketDataValues v,
        SectorMedians? sectorMedians,
        int? stockSectorId)
        => BuildMethodEstimates(v, sectorMedians, stockSectorId)
            .Select(e => new FairValueMethodResult(e.Name, e.Value, IsOutlier: false))
            .ToList();
}
