namespace Meezan.Domain.Services.MoneyFacts;

public sealed record SpentDayFact(DateOnly On, decimal Essentials, decimal Extras);
