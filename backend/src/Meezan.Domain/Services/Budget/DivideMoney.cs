using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Budget;

/// <summary>Commitments first, then the emergency fund, and the rest is for the month. The three always add up to the money in hand.</summary>
public static class DivideMoney
{
    public static DivideMoneyResult Calculate(DivideMoneyInput input)
    {
        var free = Math.Max(0, input.InHand - input.Reserved - input.NotIncome);
        var emergency = input.EmergencyDue <= free ? input.EmergencyDue : Rounding.DownTo50(free);
        var left = Rounding.Money(input.InHand - input.Reserved - emergency);

        // Money that has not arrived yet was not overspent.
        var toCover = left < 0 && input.Income >= input.Reserved ? -left : Math.Max(0, -input.InHand);
        return new(input.Reserved, emergency, left, toCover);
    }
}
