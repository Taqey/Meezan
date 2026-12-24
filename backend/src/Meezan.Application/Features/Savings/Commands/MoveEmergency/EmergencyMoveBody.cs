namespace Meezan.Application.Features.Savings.Commands.MoveEmergency;

/// <summary>Between savings and the emergency fund. The money in hand does not change.</summary>
/// <param name="SavingsId">Omitted on the way out: cash savings.</param>
public sealed record EmergencyMoveBody(EmergencyMoveWay Way, decimal Amount, long? SavingsId = null);
