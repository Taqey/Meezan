namespace Meezan.Application.Features.Settings.Queries.GetReference;

public sealed record AdminGoldDto(int Karat, decimal PricePerGram, DateOnly PricedOn, string Source, DateTime UpdatedAt, decimal? BuyPerGram, DateTime? PricedAt);
