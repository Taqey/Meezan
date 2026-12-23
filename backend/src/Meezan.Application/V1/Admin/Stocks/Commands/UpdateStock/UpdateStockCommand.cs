using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Commands.UpdateStock;

public sealed record UpdateStockCommand(string Ticker, SaveStockBody Body) : IRequest<ApiResponse>;
