using Meezan.Application.Common.Models.Stocks;

namespace Meezan.Application.Features.Indices.Services;

/// <summary>
/// Pure check that uploaded constituent weights add up to ~100% (overall, or per sector
/// when the file mixes sectors). Returns the Arabic warning shown to the admin, or null.
/// </summary>
public static class IndexWeightValidator
{
    private const decimal MinimumTotal = 99.0m;
    private const decimal MaximumTotal = 101.0m;

    public static string? GetWarning(IReadOnlyCollection<ParsedConstituentDto> constituents, bool isSectoralUpload)
    {
        if (isSectoralUpload)
            return null;

        var weighted = constituents.Where(HasWeight).ToList();
        if (weighted.Count == 0)
            return null;

        return CountDistinctSectors(constituents) > 1
            ? GetPerSectorWarning(constituents)
            : GetTotalWarning(weighted);
    }

    private static string? GetPerSectorWarning(IReadOnlyCollection<ParsedConstituentDto> constituents)
    {
        var anomalies = new List<string>();
        var groups = constituents.GroupBy(c => (c.SectorEn ?? c.SectorAr ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase);

        foreach (var group in groups)
        {
            var weights = group.Where(HasWeight).ToList();
            if (weights.Count == 0)
                continue;

            var sum = weights.Sum(c => c.Weight!.Value);
            if (IsOutOfRange(sum))
                anomalies.Add($"{group.Key}: {sum:F2}%");
        }

        return anomalies.Count == 0
            ? null
            : $"تنبيه: مجموع أوزان بعض القطاعات لا يساوي 100% ({string.Join(", ", anomalies)})";
    }

    private static string? GetTotalWarning(IReadOnlyCollection<ParsedConstituentDto> weighted)
    {
        var total = weighted.Sum(c => c.Weight!.Value);
        return IsOutOfRange(total)
            ? $"تنبيه: إجمالي أوزان المؤشر لا يساوي 100% (المجموع الفعلي: {total:F2}%)"
            : null;
    }

    private static int CountDistinctSectors(IEnumerable<ParsedConstituentDto> constituents)
        => constituents
            .Select(c => c.SectorEn ?? c.SectorAr)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

    private static bool HasWeight(ParsedConstituentDto c) => c.Weight.HasValue && c.Weight.Value > 0;

    private static bool IsOutOfRange(decimal sum) => sum < MinimumTotal || sum > MaximumTotal;
}
