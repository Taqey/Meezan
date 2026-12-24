using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Budget;

public static class MoneyInHand
{
    /// <summary>May be negative. What is reserved is not taken off it.</summary>
    public static decimal Calculate(MoneyInHandInput input) =>
        Rounding.Money(input.Income + input.Taken - input.Expenses - input.CommitmentsPaid - input.MovedToSavings);
}
