using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetStocks;

public sealed record GetStocksQuery(StockQuery Query) : IRequest<ApiResponse<PageDto<StockRowDto>>>;
