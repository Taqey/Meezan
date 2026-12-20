using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ReactivateStocks;

public sealed record ReactivateStocksCommand(
    List<string>? Tickers) : IRequest<ApiResponse<ReactivateSelectedResultDto>>;
