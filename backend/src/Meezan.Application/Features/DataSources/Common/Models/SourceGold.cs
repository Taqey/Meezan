namespace Meezan.Application.Features.DataSources.Common.Models;

/// <summary>What the page says at one moment, in pounds for a gram without workmanship.</summary>
/// <param name="Sell">21 karat, what the shop asks for.</param>
/// <param name="Buy">21 karat, what the shop pays.</param>
/// <param name="AboveWorld">How far the page says its sell price is above the world price; negative when below.</param>
/// <param name="Others">The page's own other karats, only to check that it agrees with itself.</param>
public sealed record SourceGold(decimal Sell, decimal Buy, decimal AboveWorld, decimal PoundSell, decimal PoundBuy, DateTime AtUtc, string Source, IReadOnlyList<SourceGoldKarat> Others);
