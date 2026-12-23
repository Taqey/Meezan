namespace Meezan.Domain.Money.Rules;

public sealed record InstalmentRateInput(decimal Amount, int EveryMonths, decimal? YearlyRate = null, decimal? CashPrice = null, int? PaymentsTotal = null);
