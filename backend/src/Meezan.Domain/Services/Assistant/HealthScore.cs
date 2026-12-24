using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

/// <summary>Financial health out of 100.</summary>
public static class HealthScore
{
    private const decimal SafeDebt = 0.36m;
    private const decimal HeavyDebt = 0.5m;
    private const decimal FullSurplus = 0.2m;

    public static HealthScoreResult Calculate(HealthScoreInput input)
    {
        var hasIncome = input.UsualIncome > 0;
        HealthPart[] parts =
        [
            Part(HealthPartCode.Emergency, 30, input.Target > 0 ? input.Saved / input.Target : 0),
            Part(HealthPartCode.Debt, 25, hasIncome ? (HeavyDebt - input.DebtPayments / input.UsualIncome) / (HeavyDebt - SafeDebt) : 0),
            Part(HealthPartCode.Surplus, 25, hasIncome ? input.UsualSurplus / input.UsualIncome / FullSurplus : 0),
            Part(HealthPartCode.Plan, 20, KeptToPlan(input.ExtrasSpent, input.ExtrasLimit)),
        ];
        return new(parts.Sum(p => p.Score), parts, parts.MinBy(p => (double)p.Score / p.OutOf)!.Code);
    }

    private static HealthPart Part(HealthPartCode code, int outOf, decimal ratio) =>
        new(code, (int)decimal.Round(outOf * Math.Clamp(ratio, 0, 1), MidpointRounding.AwayFromZero), outOf);

    private static decimal KeptToPlan(decimal spent, decimal limit)
    {
        if (spent <= limit) return 1;
        return limit > 0 ? 1 - (spent - limit) / limit : 0;
    }
}
