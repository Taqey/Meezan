using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
public sealed class FundSyncLogDetailDoc
{
    [BsonElement("fundSyncLogId")] public int FundSyncLogId { get; set; }
    [BsonElement("fundId")] public int FundId { get; set; }
    [BsonElement("fundCode")] public string FundCode { get; set; } = "";
    [BsonElement("status")] public int Status { get; set; }
    [BsonElement("errorMessage")] public string? ErrorMessage { get; set; }
    [BsonElement("attemptedAt")] public DateTime AttemptedAt { get; set; }
}
