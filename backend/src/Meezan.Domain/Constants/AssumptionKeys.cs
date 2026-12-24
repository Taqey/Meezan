namespace Meezan.Domain.Constants;

/// <summary>Rates are percent points a year.</summary>
public static class AssumptionKeys
{
    public const string Inflation = "inflation";
    public const string ReferenceRate = "referenceRate";
    public const string DebtMargin = "debtMargin";
    public const string DtiSafe = "dti.safe";
    public const string DtiCaution = "dti.caution";
    public const string DtiHigh = "dti.high";
    public const string RiskFreeNet = "riskFree.net";
    public const string RiskFreeGross = "riskFree.gross";

    /// <summary>Followed by a bucket: return.core, return.capital_preservation.</summary>
    public const string ReturnPrefix = "return.";
}
