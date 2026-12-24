namespace Meezan.Application.Features.Assistant.Queries.GetEmergency;

public sealed record EmergencyDto(
    decimal Saved,
    decimal Target,
    int Months,
    decimal MonthlyNeed,
    decimal SuggestedTransfer,
    bool MovedThisMonth,
    int? MonthsToFinish = null);
