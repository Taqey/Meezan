using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Queries.GetEmergency;

/// <param name="SuggestedTransfer">Still to move this month, the same amount as on home.</param>
/// <param name="Percent">Of the income of this month; 0 before any income is recorded.</param>
/// <param name="IsEstimate">The target comes from the income, until there is about a month of records.</param>
public sealed record EmergencyDto(
    decimal Saved,
    decimal Target,
    int Months,
    decimal MonthlyNeed,
    decimal SuggestedTransfer,
    decimal Percent,
    IReadOnlyList<EmergencyFact> Facts,
    bool MovedThisMonth,
    int? MonthsToFinish = null,
    bool? IsEstimate = null);
