using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class StockEventDocument
{
    /// <summary>ticker:kind:day, so the same event is kept once.</summary>
    public required string Id { get; init; }
    public required string Ticker { get; init; }
    public required string Kind { get; init; }
    public DateTime Day { get; init; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? Amount { get; init; }
    public DateTime? PaidOn { get; init; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? Ratio { get; init; }
    public bool IsApproximate { get; init; }
    public DateTime FirstSeenAt { get; init; }
}
