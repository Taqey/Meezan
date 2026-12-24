namespace Meezan.Domain.Services.MoneyFacts;

/// <param name="ReservedSoFar">Set aside in earlier months.</param>
/// <param name="MonthlyReserve">This month's part.</param>
/// <param name="Payment">This month's.</param>
/// <param name="IsSetAside">The user put this month's share aside.</param>
public sealed record CommitmentPicture(
    CommitmentFact Fact,
    decimal ReservedSoFar,
    decimal MonthlyReserve,
    InstalmentFact? Payment,
    bool IsSetAside,
    bool IsDueNow,
    double YearlyRate,
    decimal EarlyPaymentSaving,
    decimal? OwedAfterPayout,
    bool CanReceivePayout)
{
    public bool IsPaid => Payment is not null;
    public bool IsFinished => Fact.PaymentsLeft == 0;
    public decimal ReservedNow => IsPaid ? 0 : ReservedSoFar + MonthlyReserve;
}
