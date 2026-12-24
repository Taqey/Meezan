namespace Meezan.Application.Features.DataSources.Common.Dtos;

public sealed record RefreshStocksBody(IReadOnlyList<string> Tickers);
