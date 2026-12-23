namespace Meezan.Domain.Market.Rules;

/// <param name="GapPct">(price ÷ value − 1) × 100. Negative means the price is below fair value.</param>
public sealed record FairValueResult(FairMethod Method, decimal Value, decimal GapPct);
