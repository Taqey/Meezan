using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
public sealed class FundSyncLogDoc
{
    [BsonElement("id")] public int Id { get; set; }
    [BsonElement("runAt")] public DateTime RunAt { get; set; }
    [BsonElement("finishedAt")] public DateTime? FinishedAt { get; set; }
    [BsonElement("status")] public int Status { get; set; }
    [BsonElement("totalFunds")] public int TotalFunds { get; set; }
    [BsonElement("updatedFunds")] public int UpdatedFunds { get; set; }
    [BsonElement("failedFunds")] public int FailedFunds { get; set; }
    [BsonElement("skippedFunds")] public int SkippedFunds { get; set; }
    [BsonElement("errorSummary")] public string? ErrorSummary { get; set; }
    [BsonElement("triggeredBy")] public string TriggeredBy { get; set; } = "Scheduled";
    [BsonElement("mode")] public string Mode { get; set; } = "Full";
    [BsonElement("durationSeconds")] public int DurationSeconds { get; set; }
}
