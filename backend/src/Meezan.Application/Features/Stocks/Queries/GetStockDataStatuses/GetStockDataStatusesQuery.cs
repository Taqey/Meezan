using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Queries.GetStockDataStatuses;

public sealed record GetStockDataStatusesQuery : IRequest<ApiResponse<PaginationDto<StockDataStatusItem>>>;
