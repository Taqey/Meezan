namespace Meezan.Domain.Services.Stocks;

/// <summary>Either a fit, or the reason there is none.</summary>
public sealed record StockMeasure(StockFit? Fit, StockRefusal? Refusal);
