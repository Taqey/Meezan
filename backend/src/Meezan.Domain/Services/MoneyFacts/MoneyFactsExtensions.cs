namespace Meezan.Domain.Services.MoneyFacts;

public static class MoneyFactsExtensions
{
    /// <summary>The same facts as they were the day before, to close a month that ends on this day.</summary>
    public static MoneyFacts Until(this MoneyFacts facts, DateOnly day) => facts with
    {
        Today = day.AddDays(-1),
        Payments = [.. facts.Payments.Where(p => p.On < day)],
        Spending = [.. facts.Spending.Where(s => s.On < day)],
        Movements = [.. facts.Movements.Where(m => m.On < day)],
        Instalments = [.. facts.Instalments.Where(i => i.On < day)],
        SetAside = [.. facts.SetAside.Where(s => s.On < day)],
    };
}
