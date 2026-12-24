using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshShariah;

public sealed record RefreshShariahCommand : IRequest<ApiResponse<SyncResultDto>>;
