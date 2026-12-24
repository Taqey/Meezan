using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshIndices;

public sealed record RefreshIndicesCommand : IRequest<ApiResponse<SyncResultDto>>;
