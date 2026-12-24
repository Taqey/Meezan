namespace Meezan.Domain.Services.Budget;

/// <param name="Taken">From savings, from the reserve or borrowed.</param>
public sealed record MoneyInHandInput(decimal Income, decimal Taken, decimal Expenses, decimal CommitmentsPaid, decimal MovedToSavings);
