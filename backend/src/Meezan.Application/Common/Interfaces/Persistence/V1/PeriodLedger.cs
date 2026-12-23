namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>
/// The sums of one stretch of days. Money in hand = CarriedIn of the period + Received + MovementsInHand − Essentials − Extras − CommitmentsPaid.
/// </summary>
/// <param name="Received">All payments.</param>
/// <param name="Essentials">Expenses on essential categories.</param>
/// <param name="Extras">The other expenses.</param>
/// <param name="CommitmentsPaid">Instalments paid.</param>
/// <param name="CoveredOrBorrowed">Taken from savings or borrowed; adds to the money in hand.</param>
/// <param name="MovedToSavings">Positive amount that left the money in hand for savings.</param>
public sealed record PeriodLedger(decimal Received, decimal Essentials, decimal Extras, decimal CommitmentsPaid, decimal CoveredOrBorrowed, decimal MovedToSavings);
