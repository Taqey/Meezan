using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using MongoDB.Driver;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Seed.Market;

/// <summary>Dividends and detected splits, one line each, beside the saved closes.</summary>
internal static class SavedStockEvents
{
    private static readonly string[] Place = ["backend", "tools", "Meezan.Seed", "Data", "stock-events.json"];
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static List<SavedStockEvent> Read(SourceFiles files) => files.Repository(Place).Deserialize<List<SavedStockEvent>>(Json) ?? [];

    public static async Task<int> WriteAsync(MeezanMongoContext mongo, string repository, CancellationToken cancellationToken)
    {
        var documents = await mongo.StockEvents.Find(_ => true).SortBy(x => x.Id).ToListAsync(cancellationToken);
        var lines = documents.Select(x => JsonSerializer.Serialize(new SavedStockEvent(StockEventStore.ToEvent(x), x.FirstSeenAt), Json));
        await File.WriteAllTextAsync(Path.Combine([repository, .. Place]), $"[\n{string.Join(",\n", lines)}\n]\n", cancellationToken);
        return documents.Count;
    }
}
