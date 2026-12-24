namespace Meezan.Domain.Enums.Money;

public enum CommitmentPaymentKind
{
    /// <summary>The instalment was paid. Leaves the money in hand.</summary>
    Paid,

    /// <summary>Set aside by hand. Stays in hand.</summary>
    Reserved,

    /// <summary>Taken back from what was set aside. Raises the next months.</summary>
    Taken
}
