using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ConfirmStockRemovals;

public sealed record ConfirmStockRemovalsCommand(
    List<string>? Tickers,
    string? Reason) : IRequest<ApiResponse<ConfirmRemovalsResultDto>>;
