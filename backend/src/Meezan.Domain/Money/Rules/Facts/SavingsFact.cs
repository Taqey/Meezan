namespace Meezan.Domain.Money.Rules.Facts;

public sealed record SavingsFact(SavingsKind Kind, decimal Amount, bool CountsForEmergency);
