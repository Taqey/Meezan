namespace Meezan.Domain.Money.Rules.Facts;

public sealed record MovementFact(DateOnly On, SavingsMovementKind Kind, decimal InHandChange);
