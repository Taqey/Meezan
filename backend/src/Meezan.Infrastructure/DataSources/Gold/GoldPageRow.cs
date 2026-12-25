namespace Meezan.Infrastructure.DataSources.Gold;

/// <param name="AboveWorld">How far the page says the sell price is above the world price.</param>
internal sealed record GoldPageRow(decimal Sell, decimal Buy, decimal AboveWorld);
