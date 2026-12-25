namespace Meezan.Domain.Services.Portfolio;

/// <param name="Reward">Expected return above the safe rate ÷ volatility.</param>
/// <param name="MarketPlace">Its place by return above the safe rate ÷ beta, or null when it does not move with the index.</param>
public sealed record StockRank(string Ticker, double Reward, int? MarketPlace);
