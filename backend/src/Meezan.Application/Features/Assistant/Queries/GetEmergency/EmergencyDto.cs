using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Queries.GetEmergency;

/// <param name="SuggestedTransfer">Still to move this month, the same amount as on home.</param>
/// <param name="Percent">Of the income of this month; 0 before any income is recorded.</param>
/// <param name="IsEstimate">The target stands on a guess of the essentials.</param>
/// <param name="Taken">Used this month.</param>
/// <param name="RefillMonths">Months to put it back at this month's pace.</param>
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
    bool? IsEstimate = null,
    decimal? Taken = null,
    int? RefillMonths = null);
