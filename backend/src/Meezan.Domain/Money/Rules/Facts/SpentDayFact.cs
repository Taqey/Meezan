namespace Meezan.Domain.Money.Rules.Facts;

public sealed record SpentDayFact(DateOnly On, decimal Essentials, decimal Extras);
