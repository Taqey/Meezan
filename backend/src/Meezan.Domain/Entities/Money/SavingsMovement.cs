using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>
/// A move between the money in hand and savings, or money borrowed to cover an overspend. Never income, never an expense.
/// Both effects are signed, so money in hand is a plain sum and undo is the opposite of <see cref="SavingsChange"/>.
/// </summary>
public sealed class SavingsMovement
{
    private SavingsMovement() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public SavingsMovementKind Kind { get; private set; }
    public decimal InHandChange { get; private set; }
    public decimal SavingsChange { get; private set; }
    public long? SavingsAccountId { get; private set; }
    public SavingsAccount? SavingsAccount { get; private set; }

    /// <summary>The gam'eya of a payout, or the debt created by borrowing.</summary>
    public long? CommitmentId { get; private set; }
    public Commitment? Commitment { get; private set; }

    /// <summary>The payment whose money went to savings; undone with it.</summary>
    public long? PaymentId { get; private set; }
    public Payment? Payment { get; private set; }
    public DateOnly MovedOn { get; private set; }
    public DateTime CreatedAt { get; private set; }

    /// <summary>In hand to savings.</summary>
    public static SavingsMovement Transfer(SavingsAccount account, decimal amount, DateOnly day, DateTime now) =>
        New(account.UserId, SavingsMovementKind.Transfer, -Positive(amount), amount, day, now, account);

    /// <summary>The part of a payment that was sent to savings on arrival.</summary>
    public static SavingsMovement FromPayment(SavingsAccount account, Payment payment, decimal amount, DateTime now) =>
        New(account.UserId, SavingsMovementKind.PaymentShare, -Positive(amount), amount, payment.ReceivedOn, now, account, payment: payment);

    /// <summary>What was left of a month, moved when it closed.</summary>
    public static SavingsMovement Leftover(SavingsAccount account, decimal amount, DateOnly day, DateTime now) =>
        New(account.UserId, SavingsMovementKind.Leftover, -Positive(amount), amount, day, now, account);

    /// <summary>A gam'eya payout goes straight to savings and never passes through the money in hand.</summary>
    public static SavingsMovement FromPayout(SavingsAccount account, Commitment gameya, decimal amount, DateOnly day, DateTime now) =>
        New(account.UserId, SavingsMovementKind.Payout, 0, Positive(amount), day, now, account, gameya);

    /// <summary>Savings back to the money in hand.</summary>
    public static SavingsMovement Cover(SavingsAccount account, decimal amount, DateOnly day, DateTime now) =>
        New(account.UserId, SavingsMovementKind.Cover, Positive(amount), -amount, day, now, account);

    /// <summary>Borrowed from someone; the debt is its own commitment.</summary>
    public static SavingsMovement Borrow(Commitment debt, decimal amount, DateOnly day, DateTime now) =>
        New(debt.UserId, SavingsMovementKind.Borrow, Positive(amount), 0, day, now, debt: debt);

    /// <summary>Money that was set aside for a commitment in earlier months, taken back to the hand.</summary>
    public static SavingsMovement TakeReserve(Commitment commitment, decimal amount, DateOnly day, DateTime now) =>
        New(commitment.UserId, SavingsMovementKind.Cover, Positive(amount), 0, day, now, debt: commitment);

    private static SavingsMovement New(string userId, SavingsMovementKind kind, decimal inHand, decimal savings, DateOnly day, DateTime now, SavingsAccount? account = null, Commitment? debt = null, Payment? payment = null) =>
        new()
        {
            UserId = userId,
            Kind = kind,
            InHandChange = inHand,
            SavingsChange = savings,
            MovedOn = day,
            CreatedAt = now,
            SavingsAccount = account,
            Commitment = debt,
            Payment = payment
        };

    private static decimal Positive(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return amount;
    }
}
