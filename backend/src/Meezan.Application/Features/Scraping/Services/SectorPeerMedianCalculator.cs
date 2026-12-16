namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Statistical peer-median and Tukey-IQR outlier fence helpers used by <see cref="FairValueCalculator"/>.
/// </summary>
public static class SectorPeerMedianCalculator
{
    private const double IqrMultiplier = 1.5;
    public const double MaxValidPeRatio = 100.0;
    public const double MaxValidPbRatio = 20.0;

    public static Dictionary<int, SectorMedians> ComputeSectorMedians(IReadOnlyList<SectorPeerData> peerData)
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
                    .Where(p => p.PeRatio.HasValue && p.PeRatio.Value > 0 && (double)p.PeRatio.Value <= MaxValidPeRatio)
                    .Select(p => (double)p.PeRatio!.Value)
                    .ToList(),
                PbValues: peers
                    .Where(p => p.PbRatio.HasValue && p.PbRatio.Value > 0 && (double)p.PbRatio.Value <= MaxValidPbRatio)
                    .Select(p => (double)p.PbRatio!.Value)
                    .ToList(),
                Peers: peers
            );
        }

        return result;
    }

    public static (double Lower, double Upper) ComputeIqrBounds(List<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();

        static double Percentile(List<double> s, double p)
        {
            double idx = p * (s.Count - 1);
            int lo = (int)Math.Floor(idx);
            int hi = (int)Math.Ceiling(idx);
            double frac = idx - lo;
            return lo == hi ? s[lo] : s[lo] + frac * (s[hi] - s[lo]);
        }

        double q1 = Percentile(sorted, 0.25);
        double q3 = Percentile(sorted, 0.75);
        double iqr = q3 - q1;

        return (Lower: q1 - IqrMultiplier * iqr, Upper: q3 + IqrMultiplier * iqr);
    }

    public static double? ComputeMedianExcludingSelf(IReadOnlyList<double> allValues, double? selfValue)
    {
        var values = allValues.ToList();
        if (selfValue.HasValue)
        {
            int idx = values.FindIndex(v => Math.Abs(v - selfValue.Value) < 1e-9);
            if (idx >= 0) values.RemoveAt(idx);
        }

        if (values.Count == 0) return null;

        values.Sort();
        int mid = values.Count / 2;
        return values.Count % 2 == 1
            ? values[mid]
            : (values[mid - 1] + values[mid]) / 2.0;
    }
}
