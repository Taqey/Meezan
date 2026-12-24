namespace Meezan.Domain.Services.DecisionTools;

public sealed record TrueLoanRateInput(double Amount, double FlatRate, double Years, double FeePercent);
