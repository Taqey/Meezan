using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStock;

public sealed record UpdateStockCommand(string Ticker, SaveStockBody Body) : IRequest<ApiResponse>;
