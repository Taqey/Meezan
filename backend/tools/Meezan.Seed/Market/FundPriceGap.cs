using Meezan.Application.Common.Models;
using System.Globalization;
using System.Text.Json;

namespace Meezan.Seed.Market;

/// <summary>
/// The unit prices of 24 October to 23 December 2026 that no download held, from backend/data/seed/fund-prices-gap.json. A price that is already stored stays,
/// except on the few days the file names as wrong, and only while they still hold the wrong price. So applying it again changes nothing.
/// </summary>
public sealed class FundPriceGap
{
    private const string File = "backend/data/seed/fund-prices-gap.json";
    private readonly Dictionary<string, (List<PricePoint> Days, List<(PricePoint Was, decimal Price)> Corrected)> _funds;

    private FundPriceGap(JsonElement file) => _funds = file.GetProperty("funds").EnumerateArray().ToDictionary(x => x.GetProperty("code").GetString()!, x => (
        x.GetProperty("days").EnumerateArray().Select(PointOf).ToList(),
        x.TryGetProperty("corrected", out var corrected) ? corrected.EnumerateArray().Select(y => (PointOf(y), y[2].GetDecimal())).ToList() : []));

    public IReadOnlyCollection<string> Codes => _funds.Keys;

    public static FundPriceGap Read(string repository)
    {
        using var file = JsonDocument.Parse(System.IO.File.ReadAllText(Path.Combine(repository, File)));
        return new FundPriceGap(file.RootElement);
    }

    /// <summary>What has to be written over the stored prices of a fund, oldest first.</summary>
    public IReadOnlyList<PricePoint> Missing(string code, IReadOnlyList<PricePoint> stored)
    {
        if (!_funds.TryGetValue(code, out var fund)) return [];
        var held = stored.ToDictionary(x => x.Day, x => x.Price);
        return [.. fund.Days.Where(x => !held.ContainsKey(x.Day))
            .Concat(fund.Corrected.Where(x => held.TryGetValue(x.Was.Day, out var price) && Math.Abs(price / x.Was.Price - 1) < 0.0005m).Select(x => new PricePoint(x.Was.Day, x.Price)))
            .OrderBy(x => x.Day)];
    }

    public List<PricePoint> Fill(string code, IReadOnlyList<PricePoint> stored)
    {
        var missing = Missing(code, stored).ToDictionary(x => x.Day);
        return [.. stored.Where(x => !missing.ContainsKey(x.Day)).Concat(missing.Values).OrderBy(x => x.Day)];
    }

    private static PricePoint PointOf(JsonElement pair) => new(DateOnly.ParseExact(pair[0].GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture), pair[1].GetDecimal());
}
