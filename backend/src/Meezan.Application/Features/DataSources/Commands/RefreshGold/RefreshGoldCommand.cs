using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshGold;

public sealed record RefreshGoldCommand : IRequest<ApiResponse<SyncResultDto>>;
