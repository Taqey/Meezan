namespace Meezan.Application.V1.Contracts.Money;

public sealed record GameyaBody(
    DateOnly StartMonth,
    decimal Payout,
    DateOnly PayoutMonth);
