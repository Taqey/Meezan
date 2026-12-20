using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
internal sealed class StockDoc
{
    [BsonElement("ticker")] public string Ticker { get; set; } = "";
    [BsonElement("price")] public decimal? Price { get; set; }
    [BsonElement("peRatio")] public decimal? PeRatio { get; set; }
    [BsonElement("pegRatio")] public decimal? PegRatio { get; set; }
    [BsonElement("earningsGrowthPct")] public decimal? EarningsGrowthPct { get; set; }
    [BsonElement("revenueGrowthPct")] public decimal? RevenueGrowthPct { get; set; }
    [BsonElement("updatedAtUtc")] public DateTime UpdatedAtUtc { get; set; }
}
