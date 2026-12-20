using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.NoSql.Documents;

[BsonIgnoreExtraElements]
internal sealed class NavDoc
{
    [BsonElement("slug")] public string Slug { get; set; } = "";
    [BsonElement("date")] public DateTime Date { get; set; }
    [BsonElement("nav")] public decimal Nav { get; set; }
}
