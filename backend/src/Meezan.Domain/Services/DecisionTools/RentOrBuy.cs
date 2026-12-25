using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

/// <summary>One year both ways. Nobody knows how much a home will rise, so the answer is the yearly rise that makes both equal.</summary>
public static class RentOrBuy
{
    public static RentOrBuyResult Calculate(RentOrBuyInput input)
    {
        var rentYield = input.Price > 0 ? input.MonthlyRent * 1200 / input.Price : 0;
        return new(Rounding.Money(input.MonthlyRent * 12), Rounding.Money(input.Price * input.ReturnPercent / 100), Rounding.Money(rentYield), Rounding.Money(input.ReturnPercent - rentYield));
    }
}
