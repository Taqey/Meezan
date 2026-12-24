using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.CheckNewFunds;

/// <summary>Looks for funds of the source that are not ours, with one request, and reports each of them once. It never adds a fund.</summary>
public sealed record CheckNewFundsCommand : IRequest<ApiResponse<SyncResultDto>>;
