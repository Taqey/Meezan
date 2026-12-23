namespace Meezan.Application.V1.Contracts.Market;

public sealed record SearchDto(
    IReadOnlyList<StockRowDto> Stocks,
    int StocksTotal,
    IReadOnlyList<FundRowDto> Funds,
    int FundsTotal);
