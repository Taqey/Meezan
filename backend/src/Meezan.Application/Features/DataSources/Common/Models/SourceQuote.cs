namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record SourceQuote(string Ticker, decimal Price, decimal? ChangePct, decimal? Open, decimal? High, decimal? Low, decimal? MarketCap, decimal? Pe, decimal? Pb, string Source);
