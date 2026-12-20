using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStocksLookup;

public sealed record GetAdminStocksLookupQuery : IRequest<ApiResponse<PaginationDto<AdminStockLookupItem>>>;
