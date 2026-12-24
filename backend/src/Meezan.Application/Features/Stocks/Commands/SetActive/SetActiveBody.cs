namespace Meezan.Application.Features.Stocks.Commands.SetActive;

public sealed record SetActiveBody(IReadOnlyList<string> Tickers, bool IsActive);
