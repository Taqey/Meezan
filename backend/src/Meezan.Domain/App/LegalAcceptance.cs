namespace Meezan.Domain.App;

public sealed class LegalAcceptance
{
    public long Id { get; init; }
    public required string UserId { get; init; }
    public int LegalDocumentId { get; init; }
    public DateTime AcceptedAt { get; init; }
}
