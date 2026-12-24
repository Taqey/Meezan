namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>A link to the prospectus, or to another paper of the fund when it has a name.</summary>
public sealed class FundPaper
{
    public required string Url { get; init; }
    public string? NameAr { get; init; }
    public string? NameEn { get; init; }
}
