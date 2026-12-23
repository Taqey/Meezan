namespace Meezan.Domain.Money.Rules;

public sealed record DuePayment(string Name, decimal Amount, DateOnly On);
