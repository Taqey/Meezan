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

    public const string Certificate = "certificate.3y";
    public const string SchoolFees = "school.feeGrowth";

    /// <summary>Followed by the days to maturity: bill.364. The yearly yield before tax.</summary>
    public const string BillPrefix = "bill.";

    /// <summary>Followed by the currency: fx.usd. Pounds for one unit, the price banks buy at.</summary>
    public const string CurrencyPrefix = "fx.";

    /// <summary>Followed by a bucket: return.core, return.capital_preservation.</summary>
    public const string ReturnPrefix = "return.";
}
