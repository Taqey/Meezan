using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
public sealed class ScrapeRunLogDoc
{
    [BsonElement("id")] public int Id { get; set; }
    [BsonElement("startedAt")] public DateTime StartedAt { get; set; }
    [BsonElement("finishedAt")] public DateTime? FinishedAt { get; set; }
    [BsonElement("triggeredBy")] public string TriggeredBy { get; set; } = "Scheduled";
    [BsonElement("totalStocks")] public int TotalStocks { get; set; }
    [BsonElement("succeededStocks")] public int SucceededStocks { get; set; }
    [BsonElement("failedStocks")] public int FailedStocks { get; set; }
    [BsonElement("errorSummary")] public string? ErrorSummary { get; set; }
}
