using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
public sealed class ShariahRefreshLogDoc
{
    [BsonElement("runAt")] public DateTime RunAt { get; set; }
    [BsonElement("pctUpdatedCount")] public int PctUpdatedCount { get; set; }
    [BsonElement("skippedNoValueCount")] public int SkippedNoValueCount { get; set; }
    [BsonElement("skippedNotFoundCount")] public int SkippedNotFoundCount { get; set; }
    [BsonElement("stocksFullyRefreshedCount")] public int StocksFullyRefreshedCount { get; set; }
    [BsonElement("triggeredBy")] public string TriggeredBy { get; set; } = "Scheduled";
}
