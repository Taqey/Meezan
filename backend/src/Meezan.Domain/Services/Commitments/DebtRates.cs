namespace Meezan.Domain.Services.Commitments;

/// <summary>Yearly percent. Above high: pay the debt first. From costly to high: split with investing.</summary>
public static class DebtRates
{
    public const double High = 23;
    public const double Costly = 17;
}
