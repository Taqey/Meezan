using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.MoneyFacts;

/// <param name="EmergencyChange">Of the emergency fund.</param>
public sealed record MovementFact(DateOnly On, SavingsMovementKind Kind, decimal InHandChange, decimal EmergencyChange = 0, long Id = 0);
