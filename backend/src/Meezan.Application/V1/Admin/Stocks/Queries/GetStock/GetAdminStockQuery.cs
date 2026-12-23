using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetStock;

public sealed record GetAdminStockQuery(string Ticker) : IRequest<ApiResponse<AdminStockDto>>;
