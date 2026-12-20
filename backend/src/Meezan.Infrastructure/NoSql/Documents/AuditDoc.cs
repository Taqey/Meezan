using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
internal sealed class AuditDoc
{
    [BsonElement("source")] public string Source { get; set; } = "";
    [BsonElement("action")] public string Action { get; set; } = "";
    [BsonElement("itemsAffected")] public int ItemsAffected { get; set; }
    [BsonElement("success")] public bool Success { get; set; }
    [BsonElement("message")] public string? Message { get; set; }
    [BsonElement("createdAtUtc")] public DateTime CreatedAtUtc { get; set; }
}
