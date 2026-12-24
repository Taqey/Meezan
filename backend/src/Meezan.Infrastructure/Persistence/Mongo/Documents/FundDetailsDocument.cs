namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class FundDetailsDocument
{
    /// <summary>The fund code.</summary>
    public required string Id { get; init; }
    public string? DescriptionAr { get; init; }
    public string? DescriptionEn { get; init; }

    /// <summary>An admin wrote the description, so the import leaves it alone.</summary>
    public bool IsWrittenByHand { get; init; }
    /// <summary>What the prospectus allows, read by hand: the import never touches these three.</summary>
    public List<FundLimit> Limits { get; init; } = [];
    public List<FundRule> Rules { get; init; } = [];
    public List<FundPaper> Papers { get; init; } = [];
    public FundAnalysis? Analysis { get; init; }

    /// <summary>Codes of similar funds, best match first.</summary>
    public List<string> Similar { get; init; } = [];
    public DateTime UpdatedAt { get; init; }
}
