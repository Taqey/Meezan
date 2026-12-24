namespace Meezan.Application.Features.Stocks.Common.Models;

/// <summary>What one user did with a stock.</summary>
public sealed record StockMarks(bool IsFavourite, bool IsPicked);
