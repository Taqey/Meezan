namespace Meezan.Domain.Services.Savings;

/// <param name="Share">Part of the usual surplus that the plan keeps for the fund, 0 to 1.</param>
public sealed record EmergencyFundResult(int Months, decimal MonthlyNeed, decimal Target, decimal Share);
