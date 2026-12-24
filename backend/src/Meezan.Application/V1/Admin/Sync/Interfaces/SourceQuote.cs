namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public sealed record SourceQuote(string Ticker, decimal Price, decimal? ChangePct, decimal? Open, decimal? High, decimal? Low, decimal? MarketCap, decimal? Pe, decimal? Pb, string Source);
