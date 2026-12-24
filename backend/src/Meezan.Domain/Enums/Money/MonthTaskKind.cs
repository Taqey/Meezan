namespace Meezan.Domain.Enums.Money;

public enum MonthTaskKind
{
    /// <summary>Due before the month ends.</summary>
    Pay,

    /// <summary>This month's share of something due later. The money stays in hand.</summary>
    SetAside
}
