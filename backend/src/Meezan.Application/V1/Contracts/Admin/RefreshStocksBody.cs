namespace Meezan.Application.V1.Contracts.Admin;

public sealed record RefreshStocksBody(IReadOnlyList<string> Tickers);
