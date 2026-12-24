using Meezan.Domain.Assistant;

namespace Meezan.Seed.Reference;

/// <summary>Settings of the old site, and the assumption each one feeds.</summary>
public static class AssumptionSettings
{
    public static IReadOnlyList<(string Setting, string Key)> All { get; } =
    [
        ("ASSISTANT_INFLATION_RATE", AssumptionKeys.Inflation),
        ("ASSISTANT_DEBT_REF_RATE", AssumptionKeys.ReferenceRate),
        ("ASSISTANT_DEBT_MARGIN", AssumptionKeys.DebtMargin),
        ("ASSISTANT_DTI_GREEN", AssumptionKeys.DtiSafe),
        ("ASSISTANT_DTI_YELLOW", AssumptionKeys.DtiCaution),
        ("ASSISTANT_DTI_ORANGE", AssumptionKeys.DtiHigh),
        ("PUBLIC_RISK_FREE_RATE_NET", AssumptionKeys.RiskFreeNet),
        ("PUBLIC_RISK_FREE_RATE_GROSS", AssumptionKeys.RiskFreeGross),
        ("ASSISTANT_RET_INDEX", AssumptionKeys.ReturnPrefix + "core"),
        ("ASSISTANT_RET_INDEX", AssumptionKeys.ReturnPrefix + "sat"),
        ("ASSISTANT_RET_FI", AssumptionKeys.ReturnPrefix + "fi"),
        ("ASSISTANT_RET_FI", AssumptionKeys.ReturnPrefix + "capital_preservation"),
        ("ASSISTANT_RET_GOLD", AssumptionKeys.ReturnPrefix + "gold")
    ];
}
