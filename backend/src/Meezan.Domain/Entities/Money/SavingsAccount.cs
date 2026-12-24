using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>One kind of savings in one place. Removed ones stay as rows because their movements belong to past months.</summary>
public sealed class SavingsAccount
{
    private SavingsAccount() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public SavingsKind Kind { get; private set; }
    public decimal Amount { get; private set; }
    public string? Place { get; private set; }
    public DateOnly? MaturesOn { get; private set; }

    /// <summary>Cash, currency and money market funds: within reach in days. The emergency fund has its own balance since 2026-12-24 and nothing reads this.</summary>
    public bool CountsForEmergency { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? RemovedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static SavingsAccount Create(string userId, SavingsKind kind, decimal amount, string? place, DateOnly? maturesOn, bool isMoneyMarket, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        var account = new SavingsAccount { UserId = userId, CreatedAt = now };
        account.Edit(kind, amount, place, maturesOn, isMoneyMarket, now);
        return account;
    }

    public void Edit(SavingsKind kind, decimal amount, string? place, DateOnly? maturesOn, bool isMoneyMarket, DateTime now)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        (Kind, Amount, Place, MaturesOn, UpdatedAt) = (kind, amount, string.IsNullOrWhiteSpace(place) ? null : place.Trim(), maturesOn, now);
        CountsForEmergency = kind is SavingsKind.Cash or SavingsKind.Currency || (kind == SavingsKind.Funds && isMoneyMarket);
    }

    /// <summary>Adds when positive, takes when negative. It never goes below zero.</summary>
    public void Change(decimal amount, DateTime now)
    {
        if (Amount + amount < 0) throw new InvalidOperationException("The savings do not cover this amount.");
        (Amount, UpdatedAt) = (Amount + amount, now);
    }

    public void Remove(DateTime now) => RemovedAt ??= now;
}
