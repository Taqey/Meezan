using MongoDB.Bson;

namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>An answer as the source sent it. Deleted after 30 days.</summary>
public sealed class RawImportDocument
{
    public required string Id { get; init; }
    public required string Source { get; init; }
    public DateTime FetchedAt { get; init; }
    public required BsonDocument Payload { get; init; }
}
