using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Commands.CreateStock;

public sealed record CreateStockCommand(string Ticker, SaveStockBody Body) : IRequest<ApiResponse>;
