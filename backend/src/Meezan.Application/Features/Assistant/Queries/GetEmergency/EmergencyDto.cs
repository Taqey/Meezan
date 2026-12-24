namespace Meezan.Application.Features.Assistant.Queries.GetEmergency;

/// <param name="IsEstimate">The target comes from the income, until there is about a month of records.</param>
public sealed record EmergencyDto(
    decimal Saved,
    decimal Target,
    int Months,
    decimal MonthlyNeed,
    decimal SuggestedTransfer,
    bool MovedThisMonth,
    int? MonthsToFinish = null,
    bool? IsEstimate = null);
