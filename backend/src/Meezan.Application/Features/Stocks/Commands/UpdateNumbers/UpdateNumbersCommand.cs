using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Commands.UpdateNumbers;

public sealed record UpdateNumbersCommand(string Ticker, StockNumbersBody Body) : IRequest<ApiResponse>;
