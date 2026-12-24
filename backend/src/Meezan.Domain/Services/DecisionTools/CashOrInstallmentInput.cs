using Meezan.Domain.Entities.Money;

namespace Meezan.Domain.Services.DecisionTools;

public sealed record CashOrInstallmentInput(double Price, double Down, double Payment, int Months);
