using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

/// <summary>The emergency fund's part of the money in hand.</summary>
/// <param name="Amount">Still to move this month.</param>
/// <param name="Moved">Already moved this month.</param>
/// <param name="Percent">Of the income of this month.</param>
/// <param name="MovementId">This month's latest transfer, to take it back.</param>
/// <param name="Taken">Used this month, so nothing is asked back before the next one.</param>
public sealed record EmergencyPartDto(decimal Amount, decimal Moved, decimal Percent, IReadOnlyList<EmergencyFact> Facts, long? MovementId = null, decimal? Taken = null);
