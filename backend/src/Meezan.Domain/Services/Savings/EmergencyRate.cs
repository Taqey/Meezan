using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

/// <summary>Percent of the income while the fund fills: 20, 15, 10, then 5, and 5 more for irregular income below three months.</summary>
public static class EmergencyRate
{
    private const int IrregularPoints = 5;
    private const int IrregularMonths = 3;

    public static (decimal Percent, IReadOnlyList<EmergencyFact> Facts) Of(IReadOnlyCollection<IncomeKind> kinds, decimal saved, decimal target, decimal monthlyNeed)
    {
        if (saved >= target) return (0, []);
        var (percent, fact) = saved < monthlyNeed ? (20m, EmergencyFact.UnderMonth)
            : saved * 3 < target ? (15m, EmergencyFact.UnderThird)
            : saved * 3 < target * 2 ? (10m, EmergencyFact.UnderTwoThirds)
            : (5m, EmergencyFact.NearlyFull);
        var irregular = kinds.Count > 0 && !kinds.Contains(IncomeKind.Salary) && saved < monthlyNeed * IrregularMonths;
        return irregular ? (percent + IrregularPoints, [fact, EmergencyFact.Irregular]) : (percent, [fact]);
    }
}
