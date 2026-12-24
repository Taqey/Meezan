namespace Meezan.Domain.Services.MoneyFacts;

/// <param name="ReservedSoFar">Set aside in earlier months.</param>
/// <param name="MonthlyReserve">This month's part.</param>
public sealed record CommitmentPicture(
    CommitmentFact Fact,
    decimal ReservedSoFar,
    decimal MonthlyReserve,
    bool IsPaid,
    bool IsDueNow,
    double YearlyRate,
    decimal EarlyPaymentSaving,
    decimal? OwedAfterPayout,
    bool CanReceivePayout)
{
    public bool IsFinished => Fact.PaymentsLeft == 0;
    public decimal ReservedNow => IsPaid ? 0 : ReservedSoFar + MonthlyReserve;
}
