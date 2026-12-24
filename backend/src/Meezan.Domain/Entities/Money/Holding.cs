using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>Something the user bought for the plan. It also raises the savings account it sits in.</summary>
public sealed class Holding
{
    private Holding() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public AssetClass AssetClass { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly BoughtOn { get; private set; }
    public long? SavingsAccountId { get; private set; }
    public SavingsAccount? SavingsAccount { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Holding Create(string userId, AssetClass assetClass, decimal amount, DateOnly boughtOn, SavingsAccount? account, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return new Holding { UserId = userId, AssetClass = assetClass, Amount = amount, BoughtOn = boughtOn, SavingsAccount = account, CreatedAt = now };
    }
}
