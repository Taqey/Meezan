namespace Meezan.Application.V1.Market.ReadServices;

/// <summary>What one user did with a stock.</summary>
public sealed record StockMarks(bool IsFavourite, bool IsPicked);
