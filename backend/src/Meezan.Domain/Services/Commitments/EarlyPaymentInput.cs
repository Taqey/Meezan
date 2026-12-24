namespace Meezan.Domain.Services.Commitments;

public sealed record EarlyPaymentInput(decimal Amount, int EveryMonths, int PaymentsLeft, double YearlyRate);
