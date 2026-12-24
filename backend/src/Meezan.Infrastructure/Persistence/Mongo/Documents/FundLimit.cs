namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class FundLimit
{
    public required string NameAr { get; init; }
    public required string NameEn { get; init; }
    public double Min { get; init; }
    public double Max { get; init; }
    public bool IsDefensive { get; init; }
    public string? NoteAr { get; init; }
    public string? NoteEn { get; init; }
}
