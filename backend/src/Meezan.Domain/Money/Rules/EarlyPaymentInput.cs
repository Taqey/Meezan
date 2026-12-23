namespace Meezan.Domain.Money.Rules;

public sealed record EarlyPaymentInput(decimal Amount, int EveryMonths, int PaymentsLeft, double YearlyRate);
