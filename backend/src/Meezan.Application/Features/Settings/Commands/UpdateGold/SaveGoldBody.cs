namespace Meezan.Application.Features.Settings.Commands.UpdateGold;

/// <param name="BuyPerGram">What a shop pays. Gold by weight cannot be valued without it.</param>
public sealed record SaveGoldBody(decimal PricePerGram, DateOnly PricedOn, string Source, decimal? BuyPerGram = null);
