using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Commands.SetActive;

/// <summary>An inactive stock keeps its rows and history, and leaves the lists.</summary>
public sealed record SetActiveCommand(SetActiveBody Body) : IRequest<ApiResponse<BulkResultDto>>;
