using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class FinancialStatementDocument
{
    [BsonId]
    public string Id { get; set; } = string.Empty;
    public string Ticker { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Quarter { get; set; } = string.Empty;
    public string StatementType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string StoredRelativePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string Status { get; set; } = "PendingExtraction";
    public DateTime UploadedAt { get; set; }
    public string? UploadedBy { get; set; }
}
