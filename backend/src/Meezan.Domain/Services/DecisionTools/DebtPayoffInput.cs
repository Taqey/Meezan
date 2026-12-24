using Meezan.Domain.Entities.Money;

namespace Meezan.Domain.Services.DecisionTools;

public sealed record DebtPayoffInput(double Balance, double YearlyRate, double Payment, double Extra);
