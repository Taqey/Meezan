namespace Meezan.Application.Features.Portfolio.Queries.RankStocks;

/// <param name="ExpectedReturn">Percent a year, dividends of the last year included.</param>
/// <param name="Volatility">Percent a year.</param>
/// <param name="Beta">How much it moves when EGX 30 moves by one.</param>
/// <param name="Reward">Expected return above the safe rate for each unit of volatility. The order follows it.</param>
/// <param name="MarketPlace">Its place when measured by beta instead. Missing when it does not move with the index.</param>
public sealed record RankRowDto(string Ticker, string Name, decimal ExpectedReturn, decimal Volatility, decimal Beta, decimal Reward, int? MarketPlace = null, string? Logo = null);
