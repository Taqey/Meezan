using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Commands.UpdateNumbers;

public sealed record UpdateNumbersCommand(string Ticker, StockNumbersBody Body) : IRequest<ApiResponse>;
