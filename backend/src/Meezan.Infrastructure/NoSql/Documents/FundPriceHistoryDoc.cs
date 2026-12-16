using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
public sealed class FundPriceHistoryDoc
{
    [BsonElement("fundId")] public int FundId { get; set; }
    [BsonElement("date")] public DateTime Date { get; set; }
    [BsonElement("price")] public decimal Price { get; set; }
    [BsonElement("change")] public decimal? Change { get; set; }
    [BsonElement("performance")] public decimal? Performance { get; set; }
    [BsonElement("createdAt")] public DateTime CreatedAt { get; set; }
}
