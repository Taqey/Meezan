using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.MoneyFacts;

public sealed record SavingsFact(SavingsKind Kind, decimal Amount, bool CountsForEmergency);
