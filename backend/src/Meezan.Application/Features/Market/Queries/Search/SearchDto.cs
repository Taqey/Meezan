using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.Search;

public sealed record SearchDto(
    IReadOnlyList<StockRowDto> Stocks,
    int StocksTotal,
    IReadOnlyList<FundRowDto> Funds,
    int FundsTotal);
