namespace Meezan.Domain.Services.Portfolio;

/// <summary>Moves what is above the cap to the stocks under it, then to the picks that had nothing.</summary>
public static class WeightCap
{
    private const double Tiny = 1e-9;

    /// <summary>The cap is never under an equal split.</summary>
    public static void Apply(Dictionary<string, double> weights, IReadOnlyCollection<string> tickers, double capPercent)
    {
        var cap = Math.Max(capPercent / 100, 1d / tickers.Count);
        for (var round = 0; round < tickers.Count * 2; round++)
        {
            var over = weights.Where(w => w.Value > cap + Tiny).ToList();
            if (over.Count == 0) return;
            foreach (var (ticker, _) in over) weights[ticker] = cap;
            Spill(weights, tickers, cap, over.Sum(w => w.Value - cap));
        }
    }

    private static void Spill(Dictionary<string, double> weights, IReadOnlyCollection<string> tickers, double cap, double excess)
    {
        var room = weights.Where(w => w.Value < cap - Tiny).ToList();
        if (room.Count > 0)
        {
            var total = room.Sum(w => w.Value);
            foreach (var (ticker, weight) in room) weights[ticker] = weight + excess * weight / total;
            return;
        }

        var unused = tickers.Where(t => !weights.ContainsKey(t)).ToList();
        foreach (var ticker in unused) weights[ticker] = excess / unused.Count;
    }
}
