namespace Meezan.Domain.Entities.Users;

/// <summary>Points to exactly one stock or one fund.</summary>
public sealed class Favourite
{
    private Favourite() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public int? StockId { get; private set; }
    public int? FundId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Favourite OfStock(string userId, int stockId, DateTime now) => new() { UserId = userId, StockId = stockId, CreatedAt = now };

    public static Favourite OfFund(string userId, int fundId, DateTime now) => new() { UserId = userId, FundId = fundId, CreatedAt = now };
}
