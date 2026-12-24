using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.MoneyFacts;

public sealed record MovementFact(DateOnly On, SavingsMovementKind Kind, decimal InHandChange);
