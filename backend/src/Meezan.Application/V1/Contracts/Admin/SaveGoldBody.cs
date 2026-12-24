namespace Meezan.Application.V1.Contracts.Admin;

public sealed record SaveGoldBody(decimal PricePerGram, DateOnly PricedOn, string Source);
