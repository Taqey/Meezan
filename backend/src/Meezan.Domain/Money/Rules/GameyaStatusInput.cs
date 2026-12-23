namespace Meezan.Domain.Money.Rules;

public sealed record GameyaStatusInput(DateOnly Today, decimal Amount, bool PaidThisMonth, GameyaTerms Gameya);
