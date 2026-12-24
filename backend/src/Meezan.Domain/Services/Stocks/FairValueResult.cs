using Meezan.Domain.Enums.Stocks;

namespace Meezan.Domain.Services.Stocks;

/// <param name="GapPct">(price ÷ value − 1) × 100. Negative means the price is below fair value.</param>
public sealed record FairValueResult(FairMethod Method, decimal Value, decimal GapPct);
