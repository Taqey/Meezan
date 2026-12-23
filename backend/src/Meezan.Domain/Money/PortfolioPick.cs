namespace Meezan.Domain.Money;

/// <summary>A stock the user added to the portfolio simplifier.</summary>
public sealed class PortfolioPick
{
    public required string UserId { get; init; }
    public int StockId { get; init; }
    public DateTime AddedAt { get; init; }
}
