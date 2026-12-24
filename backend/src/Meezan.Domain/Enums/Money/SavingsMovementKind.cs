namespace Meezan.Domain.Enums.Money;

public enum SavingsMovementKind
{
    /// <summary>In hand to the emergency fund.</summary>
    Transfer,
    PaymentShare,
    Leftover,
    Payout,

    /// <summary>Savings, the emergency fund or an earlier reserve, back to the hand.</summary>
    Cover,
    Borrow,

    /// <summary>Between savings and the emergency fund.</summary>
    Shift
}
