using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>One year both ways.</summary>
public static class RentOrBuy
{
    public static RentOrBuyResult Calculate(RentOrBuyInput input)
    {
        var buy = input.MonthlyRent * 12 + input.Price * input.GrowthPercent / 100;
        var rent = input.Price * input.ReturnPercent / 100;
        var rentYield = input.Price > 0 ? input.MonthlyRent * 1200 / input.Price : 0;
        return new(Rounding.Money(buy), Rounding.Money(rent), Rounding.Money(rent - buy), Rounding.Money(rentYield));
    }
}
