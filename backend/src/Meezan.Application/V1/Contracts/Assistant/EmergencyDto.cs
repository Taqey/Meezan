namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record EmergencyDto(
    decimal Saved,
    decimal Target,
    int Months,
    decimal MonthlyNeed,
    decimal SuggestedTransfer,
    bool MovedThisMonth,
    int? MonthsToFinish = null);
