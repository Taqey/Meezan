using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Assistant;

/// <param name="SoleBreadwinner">Supports a family with no other income at home.</param>
/// <param name="EmergencyCoverage">Saved for emergencies ÷ target.</param>
/// <param name="Monthly">The amount the user chose; the suggestion is used without it.</param>
public sealed record InvestmentPlanInput(
    AssessmentAnswers Answers,
    int Age,
    bool StableIncome,
    bool SoleBreadwinner,
    decimal EmergencyCoverage,
    decimal EmergencyShare,
    decimal UsualSurplus,
    double TopDebtRate,
    decimal LumpSum,
    IReadOnlyDictionary<AssetClass, double> Returns,
    double Inflation,
    decimal? Monthly = null);
