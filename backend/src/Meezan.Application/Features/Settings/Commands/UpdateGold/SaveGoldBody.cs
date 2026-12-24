namespace Meezan.Application.Features.Settings.Commands.UpdateGold;

public sealed record SaveGoldBody(decimal PricePerGram, DateOnly PricedOn, string Source);
