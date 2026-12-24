using Meezan.Domain.Entities.Money;

namespace Meezan.Domain.Services.DecisionTools;

public sealed record TrueLoanRateResult(double TrueRate, double Payment, double ExtraPaid);
