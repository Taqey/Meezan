using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.FillIndexHistory;

/// <summary>The daily closes of every index we list. A day of ours recorded before the close is replaced by the final one.</summary>
public sealed record FillIndexHistoryCommand : IRequest<ApiResponse<SyncResultDto>>;
