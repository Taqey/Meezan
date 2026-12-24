namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminGoldDto(int Karat, decimal PricePerGram, DateOnly PricedOn, string Source, DateTime UpdatedAt);
