using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
public sealed class FundSimilarDoc
{
    [BsonElement("fundId")] public int FundId { get; set; }
    [BsonElement("similarFundId")] public int SimilarFundId { get; set; }
    [BsonElement("createdAt")] public DateTime CreatedAt { get; set; }
}
