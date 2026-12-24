using Meezan.Domain.Common;

namespace Meezan.Domain.Services.DecisionTools;

public static class InflationErosion
{
    public static InflationErosionResult Calculate(InflationErosionInput input)
    {
        var growth = Math.Pow(1 + input.Inflation / 100, input.Years);
        var worth = input.Amount / growth;
        return new(Rounding.Money(worth), Rounding.Money(input.Amount - worth), Rounding.Money(input.Amount * growth));
    }
}
