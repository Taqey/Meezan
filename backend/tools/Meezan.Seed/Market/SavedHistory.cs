using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;
using System.Globalization;
using System.Text;

namespace Meezan.Seed.Market;

/// <summary>Every stored close of the shares, or of the indices, in one file of the repository, so that dropping the databases does not lose what was fetched.</summary>
internal static class SavedHistory
{
    private static string[] Place(PriceSeriesKind kind) => ["backend", "tools", "Meezan.Seed", "Data", $"{Name(kind)}-history.json"];

    public static Dictionary<string, List<PricePoint>> Read(SourceFiles files, PriceSeriesKind kind)
    {
        var saved = files.Repository(Place(kind));
        var days = saved.Items("dates").Select(x => DateOnly.ParseExact(x.GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture)).ToList();
        return saved.Items("stocks").ToDictionary(x => x.RequiredText("ticker"), x => x.Items("pairs").Select(pair => new PricePoint(days[pair[0].GetInt32()], pair[1].GetDecimal())).ToList());
    }

    /// <summary>One line for each of them, in the same shape as the file of the old site, so a new run shows small differences.</summary>
    /// <returns>How many series and closes were written.</returns>
    public static async Task<(int Stocks, int Days)> WriteAsync(MeezanMongoContext mongo, PriceSeriesKind kind, string repository, CancellationToken cancellationToken)
    {
        var name = Name(kind);
        var years = await mongo.PriceSeries.Find(x => x.Kind == name).ToListAsync(cancellationToken);
        var stocks = years.GroupBy(x => x.Code).OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => (Ticker: x.Key, Points: x.OrderBy(year => year.Year).SelectMany(PointsOf).ToList())).ToList();
        if (stocks.Count == 0) throw new InvalidOperationException($"No {name} has a history, so the saved file was left as it is.");
        var days = stocks.SelectMany(x => x.Points.Select(point => point.Day)).Distinct().Order().ToList();
        var places = days.Select((day, at) => (day, at)).ToDictionary(x => x.day, x => x.at);

        var text = new StringBuilder("{\"dates\":[").AppendJoin(',', days.Select(x => $"\"{x:yyyy-MM-dd}\"")).Append("],\n\"stocks\":[\n");
        text.AppendJoin(",\n", stocks.Select(x => $"{{\"ticker\":\"{x.Ticker}\",\"pairs\":[{string.Join(',', x.Points.Select(point => string.Create(CultureInfo.InvariantCulture, $"[{places[point.Day]},{point.Price:0.######}]")))}]}}"));
        await File.WriteAllTextAsync(Path.Combine([repository, .. Place(kind)]), text.Append("\n]}\n").ToString(), cancellationToken);
        return (stocks.Count, stocks.Sum(x => x.Points.Count));
    }

    private static string Name(PriceSeriesKind kind) => kind.ToString().ToLowerInvariant();

    private static IEnumerable<PricePoint> PointsOf(PriceSeriesDocument year) => year.Days.Select(x => new PricePoint(new DateOnly(year.Year, 1, 1).AddDays(x.D - 1), (decimal)x.V));
}
