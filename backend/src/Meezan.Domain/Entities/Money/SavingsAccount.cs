using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Gold;

namespace Meezan.Domain.Entities.Money;

/// <summary>One kind of savings in one place. Removed ones stay as rows because their movements belong to past months.</summary>
public sealed class SavingsAccount
{
    private SavingsAccount() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public SavingsKind Kind { get; private set; }

    /// <summary>For gold by weight this is only its last value: it is worked out again from the price whenever it is read.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Gold by weight, always with its karat.</summary>
    public decimal? Grams { get; private set; }
    public byte? Karat { get; private set; }

    /// <summary>Jewellery that is worn, which zakat leaves out.</summary>
    public bool IsForWearing { get; private set; }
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

    /// <summary>Gold by weight when both are given, an amount like any other when neither is.</summary>
    public void SetGold(decimal? grams, byte? karat, bool isForWearing)
    {
        if (grams is null != karat is null || grams <= 0) throw new ArgumentException("Grams and a karat come together.", nameof(grams));
        (Grams, Karat, IsForWearing) = (grams, karat, isForWearing);
    }

    /// <summary>Puts today's value on gold by weight. Without a price the last value stays.</summary>
    public void Reprice(decimal? buy21)
    {
        if (Grams is { } grams && Karat is { } karat && buy21 is > 0) Amount = GoldPrices.Value(grams, karat, buy21.Value);
    }

    /// <summary>Adds when positive, takes when negative. It never goes below zero.</summary>
    /// <returns>What changed in the grams of gold by weight: the same share as the money.</returns>
    public decimal? Change(decimal amount, DateTime now)
    {
        if (Amount + amount < 0) throw new InvalidOperationException("The savings do not cover this amount.");
        decimal? change = null;
        if (Grams is { } grams && Amount > 0)
        {
            change = Amount + amount == 0 ? -grams : decimal.Round(grams * amount / Amount, 3, MidpointRounding.AwayFromZero);
            Grams = Math.Max(0, grams + change.Value);
        }

        (Amount, UpdatedAt) = (Amount + amount, now);
        return change;
    }

    /// <summary>Takes a change back. The same grams return, whatever the price is now.</summary>
    public void Undo(decimal amount, decimal? grams, DateTime now)
    {
        if (Grams is null || grams is null)
        {
            Change(-amount, now);
            return;
        }

        (Amount, Grams, UpdatedAt) = (Math.Max(0, Amount - amount), Math.Max(0, Grams.Value - grams.Value), now);
    }

    public void Remove(DateTime now) => RemovedAt ??= now;
}
